using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShopAPI.Application.Attributes.Commands.ToggleCategoryAttribute;
using ShopAPI.Application.Attributes.Queries.GetAttributesList;

namespace ShopAPI.WebAPI.Pages.Admin.Attributes;

public class IndexModel : AdminPageModel
{
    private const int PageSizeValue = 10;

    private readonly IMediator _mediator;

    public IndexModel(IMediator mediator, ILogger<IndexModel> logger) : base(logger)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    }

    [BindProperty(SupportsGet = true, Name = "search")]
    public string? Search { get; set; }

    // "page" — зарезервированный ключ маршрута Razor Pages (путь страницы),
    // поэтому номер страницы передаём как "p", иначе падает RedirectToPage.
    [BindProperty(SupportsGet = true, Name = "p")]
    public int PageNumber { get; set; } = 1;

    public IReadOnlyList<AttributeListItemDto> Items { get; private set; } = Array.Empty<AttributeListItemDto>();
    public int TotalCount { get; private set; }
    public int TotalPages { get; private set; }
    public int PageSize => PageSizeValue;

    public Task<IActionResult> OnGetAsync(CancellationToken ct) => ExecuteAsync(async () =>
    {
        await LoadAsync(ct);
        return Page();
    });

    public async Task<IActionResult> OnPostToggleAsync(int id, CancellationToken ct)
    {
        var result = await ExecuteAsync(async () =>
        {
            await _mediator.Send(new ToggleCategoryAttributeCommand(id), ct);
            TempData["Success"] = "Статус атрибута изменён";
            return RedirectToPage("/Admin/Attributes/Index", new { search = Search, p = PageNumber });
        });

        // Если ExecuteAsync поймал ошибку, он вернул Page(): список нужно перечитать.
        if (result is PageResult)
            await LoadAsync(ct);

        return result;
    }

    private async Task LoadAsync(CancellationToken ct)
    {
        ViewData["Title"] = "Атрибуты";

        if (PageNumber < 1)
            PageNumber = 1;

        var page = await _mediator.Send(new GetAttributesListQuery(Search, PageNumber, PageSizeValue), ct);

        TotalCount = page.TotalCount;
        TotalPages = (int)Math.Ceiling(TotalCount / (double)PageSizeValue);

        // Если страница «уехала» за пределы (например, после удаления) — показываем последнюю.
        if (TotalPages > 0 && PageNumber > TotalPages)
        {
            PageNumber = TotalPages;
            page = await _mediator.Send(new GetAttributesListQuery(Search, PageNumber, PageSizeValue), ct);
        }

        Items = page.Items;
    }
}
