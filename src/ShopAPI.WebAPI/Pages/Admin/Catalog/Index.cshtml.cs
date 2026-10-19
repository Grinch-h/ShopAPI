using MediatR;
using Microsoft.AspNetCore.Mvc;
using ShopAPI.Application.Categories.Queries.GetCategoryTree;
using ShopAPI.Application.Products.Queries.GetProductsList;

namespace ShopAPI.WebAPI.Pages.Admin.Catalog;

/// <summary>Витрина каталога: карточки категорий с переходом по уровням.</summary>
public class IndexModel : AdminPageModel
{
    private const int ProductsPreviewLimit = 60;

    private readonly IMediator _mediator;

    public IndexModel(IMediator mediator, ILogger<IndexModel> logger) : base(logger)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    }

    [BindProperty(SupportsGet = true, Name = "id")]
    public int? CategoryId { get; set; }

    /// <summary>Текущая категория; null — показываем корневые.</summary>
    public CategoryTreeNodeDto? Current { get; private set; }

    /// <summary>Подкатегории текущего уровня (или корневые).</summary>
    public IReadOnlyList<CategoryTreeNodeDto> Items { get; private set; } = Array.Empty<CategoryTreeNodeDto>();

    /// <summary>Товары — только если у категории нет детей.</summary>
    public IReadOnlyList<ProductListItemDto> Products { get; private set; } = Array.Empty<ProductListItemDto>();

    public int TotalProducts { get; private set; }

    /// <summary>Путь от корня до текущей категории (без неё самой).</summary>
    public IReadOnlyList<CategoryTreeNodeDto> Trail { get; private set; } = Array.Empty<CategoryTreeNodeDto>();

    public bool HasChildren => Items.Count > 0;

    public Task<IActionResult> OnGetAsync(CancellationToken ct) => ExecuteAsync(async () =>
    {
        await LoadAsync(ct);
        return Page();
    });

    private async Task LoadAsync(CancellationToken ct)
    {
        ViewData["Title"] = "Каталог";

        var tree = await _mediator.Send(new GetCategoryTreeQuery(), ct);

        if (CategoryId is null)
        {
            Items = tree;
            return;
        }

        var trail = new List<CategoryTreeNodeDto>();
        Current = Find(tree, CategoryId.Value, trail);

        if (Current is null)
        {
            ViewData["Title"] = "Каталог";
            ModelState.AddModelError(string.Empty, "Категория не найдена");
            Items = tree;
            return;
        }

        ViewData["Title"] = Current.Name;
        Trail = trail;
        Items = Current.Children;

        if (Current.Children.Count > 0)
            return;

        var products = await _mediator.Send(
            new GetProductsListQuery(Current.Id, null, null, 1, ProductsPreviewLimit), ct);

        Products = products.Items;
        TotalProducts = products.TotalCount;
    }

    private static CategoryTreeNodeDto? Find(
        IEnumerable<CategoryTreeNodeDto> nodes,
        int id,
        List<CategoryTreeNodeDto> trail)
    {
        foreach (var node in nodes)
        {
            if (node.Id == id)
                return node;

            trail.Add(node);

            var found = Find(node.Children, id, trail);
            if (found is not null)
                return found;

            trail.RemoveAt(trail.Count - 1);
        }

        return null;
    }
}
