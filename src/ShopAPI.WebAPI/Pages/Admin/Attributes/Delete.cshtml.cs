using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShopAPI.Application.Attributes.Commands.DeleteCategoryAttribute;
using ShopAPI.Application.Attributes.Queries.GetAttributeById;

namespace ShopAPI.WebAPI.Pages.Admin.Attributes;

public class DeleteModel : AdminPageModel
{
    private readonly IMediator _mediator;

    public DeleteModel(IMediator mediator, ILogger<DeleteModel> logger) : base(logger)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    }

    [BindProperty(SupportsGet = true, Name = "id")]
    public int Id { get; set; }

    public AttributeDetailDto? AttributeItem { get; private set; }

    public Task<IActionResult> OnGetAsync(CancellationToken ct) => ExecuteAsync(async () =>
    {
        await LoadAsync(ct);
        return Page();
    });

    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        var result = await ExecuteAsync(async () =>
        {
            await _mediator.Send(new DeleteCategoryAttributeCommand(Id), ct);
            TempData["Success"] = "Атрибут удалён";
            return RedirectToPage("/Admin/Attributes/Index");
        });

        // Ошибка (атрибут используется в категориях или у товаров есть значения):
        // ExecuteAsync вернул Page(), данные атрибута нужно перечитать для отображения.
        if (result is PageResult)
            await LoadAsync(ct);

        return result;
    }

    private async Task LoadAsync(CancellationToken ct)
    {
        ViewData["Title"] = "Удаление атрибута";
        AttributeItem = await _mediator.Send(new GetAttributeByIdQuery(Id), ct);
    }
}
