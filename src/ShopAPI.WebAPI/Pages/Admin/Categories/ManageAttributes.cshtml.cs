using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShopAPI.Application.Attributes.Queries.GetAllAttributes;
using ShopAPI.Application.Attributes.Queries.GetAttributesList;
using ShopAPI.Application.Categories.Commands.AddCategoryAttribute;
using ShopAPI.Application.Categories.Commands.RemoveCategoryAttribute;
using ShopAPI.Application.Categories.Queries.GetCategoryById;

namespace ShopAPI.WebAPI.Pages.Admin.Categories;

public class ManageAttributesModel : AdminPageModel
{
    private readonly IMediator _mediator;

    public ManageAttributesModel(IMediator mediator, ILogger<ManageAttributesModel> logger) : base(logger)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    }

    [BindProperty(SupportsGet = true, Name = "id")]
    public int Id { get; set; }

    public CategoryDetailDto? Category { get; private set; }

    /// <summary>Атрибуты, которых нет ни у категории, ни у её предков.</summary>
    public IReadOnlyList<AttributeListItemDto> Available { get; private set; } = Array.Empty<AttributeListItemDto>();

    public Task<IActionResult> OnGetAsync(CancellationToken ct) => ExecuteAsync(async () =>
    {
        await LoadAsync(ct);
        return Page();
    });

    public async Task<IActionResult> OnPostAddAsync(int attributeId, CancellationToken ct)
    {
        var result = await ExecuteAsync(async () =>
        {
            await _mediator.Send(new AddCategoryAttributeCommand(Id, attributeId), ct);

            TempData["Success"] = "Атрибут добавлен категории";

            return RedirectToPage("/Admin/Categories/ManageAttributes", new { id = Id });
        });

        if (result is PageResult)
            await LoadAsync(ct);

        return result;
    }

    public async Task<IActionResult> OnPostRemoveAsync(int attributeId, CancellationToken ct)
    {
        var result = await ExecuteAsync(async () =>
        {
            await _mediator.Send(new RemoveCategoryAttributeCommand(Id, attributeId), ct);

            TempData["Success"] = "Атрибут убран у категории";

            return RedirectToPage("/Admin/Categories/ManageAttributes", new { id = Id });
        });

        if (result is PageResult)
            await LoadAsync(ct);

        return result;
    }

    private async Task LoadAsync(CancellationToken ct)
    {
        ViewData["Title"] = "Атрибуты категории";

        Category = await _mediator.Send(new GetCategoryByIdQuery(Id), ct);

        var usedIds = Category.Attributes.Select(a => a.Id).ToHashSet();
        var all = await _mediator.Send(new GetAllAttributesQuery(), ct);

        Available = all.Where(a => !usedIds.Contains(a.Id)).ToList();
    }
}
