using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShopAPI.Application.Categories.Commands.DeleteCategory;
using ShopAPI.Application.Categories.Queries.GetCategoryById;

namespace ShopAPI.WebAPI.Pages.Admin.Categories;

public class DeleteModel : AdminPageModel
{
    private readonly IMediator _mediator;

    public DeleteModel(IMediator mediator, ILogger<DeleteModel> logger) : base(logger)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    }

    [BindProperty(SupportsGet = true, Name = "id")]
    public int Id { get; set; }

    public CategoryDetailDto? Category { get; private set; }

    public Task<IActionResult> OnGetAsync(CancellationToken ct) => ExecuteAsync(async () =>
    {
        await LoadAsync(ct);
        return Page();
    });

    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        var result = await ExecuteAsync(async () =>
        {
            await _mediator.Send(new DeleteCategoryCommand(Id), ct);

            TempData["Success"] = "Категория удалена";

            return RedirectToPage("/Admin/Categories/Index");
        });

        if (result is PageResult)
            await LoadAsync(ct);

        return result;
    }

    private async Task LoadAsync(CancellationToken ct)
    {
        ViewData["Title"] = "Удаление категории";
        Category = await _mediator.Send(new GetCategoryByIdQuery(Id), ct);
    }
}
