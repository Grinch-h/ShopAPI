using MediatR;
using Microsoft.AspNetCore.Mvc;
using ShopAPI.Application.Categories.Queries.GetCategoryTree;
using ShopAPI.Application.Products.Queries.GetProductsList;

namespace ShopAPI.WebAPI.Pages.Admin.Products;

public class IndexModel : AdminPageModel
{
    private const int PageSizeValue = 10;

    private readonly IMediator _mediator;

    public IndexModel(IMediator mediator, ILogger<IndexModel> logger) : base(logger)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    }

    [BindProperty(SupportsGet = true, Name = "categoryId")]
    public int? CategoryId { get; set; }

    [BindProperty(SupportsGet = true, Name = "search")]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true, Name = "active")]
    public bool? IsActive { get; set; }

    [BindProperty(SupportsGet = true, Name = "p")]
    public int PageNumber { get; set; } = 1;

    public IReadOnlyList<ProductListItemDto> Items { get; private set; } = Array.Empty<ProductListItemDto>();
    public IReadOnlyList<CategoryOption> Categories { get; private set; } = Array.Empty<CategoryOption>();
    public IReadOnlyDictionary<int, string> CategoryNames { get; private set; } = new Dictionary<int, string>();
    public int TotalCount { get; private set; }
    public int TotalPages { get; private set; }
    public int PageSize => PageSizeValue;

    public Task<IActionResult> OnGetAsync(CancellationToken ct) => ExecuteAsync(async () =>
    {
        await LoadAsync(ct);
        return Page();
    });

    private async Task LoadAsync(CancellationToken ct)
    {
        ViewData["Title"] = "Товары";

        var tree = await _mediator.Send(new GetCategoryTreeQuery(), ct);
        var (options, names) = Walk(tree, depth: 1);

        Categories = options;
        CategoryNames = names;

        if (PageNumber < 1)
            PageNumber = 1;

        var page = await _mediator.Send(
            new GetProductsListQuery(CategoryId, Search, IsActive, PageNumber, PageSizeValue), ct);

        TotalCount = page.TotalCount;
        TotalPages = (int)Math.Ceiling(TotalCount / (double)PageSizeValue);

        if (TotalPages > 0 && PageNumber > TotalPages)
        {
            PageNumber = TotalPages;
            page = await _mediator.Send(
                new GetProductsListQuery(CategoryId, Search, IsActive, PageNumber, PageSizeValue), ct);
        }

        Items = page.Items;
    }

    private static (List<CategoryOption> Options, Dictionary<int, string> Names) Walk(
        IEnumerable<CategoryTreeNodeDto> nodes,
        int depth)
    {
        var options = new List<CategoryOption>();
        var names = new Dictionary<int, string>();

        foreach (var node in nodes)
        {
            options.Add(new CategoryOption(node.Id, node.Name, depth));
            names[node.Id] = node.Name;

            var (childOptions, childNames) = Walk(node.Children, depth + 1);
            options.AddRange(childOptions);

            foreach (var pair in childNames)
                names[pair.Key] = pair.Value;
        }

        return (options, names);
    }

    public record CategoryOption(int Id, string Name, int Depth);
}
