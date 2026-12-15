using System.Globalization;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using ShopAPI.Application.Showcase.Filters;
using ShopAPI.Application.Showcase.Queries.GetCategoryFilters;
using ShopAPI.Application.Products.Queries.GetCatalogProducts;
using ShopAPI.Application.Products.Queries.GetProductsList;
using ShopAPI.Application.Categories.Queries.GetCategoryTree;

namespace ShopAPI.WebAPI.Pages.Admin.Catalog;

// Каталог карточками: спускаемся по уровням категорий до товаров.
// На листовой категории — фильтры по атрибутам категории и сортировка по числовым.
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

    // Значения фильтров из query: f_{id} (текст), f_{id}_min, f_{id}_max, f_{id}_bool.
    // Имена без точек: привязка Razor Pages ищет ключи словаря по имени свойства,
    // а не по «attr.3.min».
    [BindProperty(SupportsGet = true)]
    public Dictionary<string, string?>? F { get; set; }

    // Сортировка из query: attr.{id} + sortDir=asc|desc
    [BindProperty(SupportsGet = true, Name = "sortBy")]
    public string? SortBy { get; set; }

    [BindProperty(SupportsGet = true, Name = "sortDir")]
    public string? SortDir { get; set; }

    // Кнопки сортировки отправляют одно поле sort=attr.{id}:asc|desc
    [BindProperty(SupportsGet = true, Name = "sort")]
    public string? Sort { get; set; }

    public CategoryTreeNodeDto? Current { get; private set; }

    public IReadOnlyList<CategoryTreeNodeDto> Items { get; private set; } = Array.Empty<CategoryTreeNodeDto>();

    public IReadOnlyList<ProductListItemDto> Products { get; private set; } = Array.Empty<ProductListItemDto>();

    public int TotalProducts { get; private set; }

    public IReadOnlyList<CategoryTreeNodeDto> Trail { get; private set; } = Array.Empty<CategoryTreeNodeDto>();

    // Описание атрибутов для фильтров: строковые значения, диапазоны, true/false
    public IReadOnlyList<AttributeFilterDescriptor> FilterDescriptors { get; private set; } = Array.Empty<AttributeFilterDescriptor>();

    // Выбранные значения фильтров: ключ — attr.{id}, attr.{id}.min, attr.{id}.max, attr.{id}.bool
    public Dictionary<string, string?> AppliedFilters { get; private set; } = new();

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

        // Админский каталог показывает и выключенные категории/товары/атрибуты.
        FilterDescriptors = await _mediator.Send(
            new GetCategoryFiltersQuery(Current.Id, IncludeInactive: true), ct);
        ApplyFilters(FilterDescriptors);

        Products = await LoadProductsAsync(Current.Id, ct);
    }

    private async Task<IReadOnlyList<ProductListItemDto>> LoadProductsAsync(int categoryId, CancellationToken ct)
    {
        var descriptors = FilterDescriptors.ToDictionary(d => d.AttributeId);
        var filters = new List<AttributeFilter>();

        foreach (var descriptor in FilterDescriptors)
        {
            var id = descriptor.AttributeId;

            if (descriptor.ValueType == "Decimal")
            {
                var min = GetNumber($"f_{id}_min");
                var max = GetNumber($"f_{id}_max");
                if (min is null && max is null)
                    continue;

                if (min is not null && max is not null && min > max)
                {
                    ModelState.AddModelError(string.Empty,
                        $"Минимальное значение для «{descriptor.Name}» не может быть больше максимального");
                    continue;
                }

                filters.Add(new AttributeFilter(descriptor.AttributeId, AttributeFilterKind.Decimal, null, min, max, null));
            }
            else if (descriptor.ValueType == "Text")
            {
                var value = F?.GetValueOrDefault($"f_{id}");
                if (string.IsNullOrWhiteSpace(value))
                    continue;

                filters.Add(new AttributeFilter(descriptor.AttributeId, AttributeFilterKind.Text, value.Trim(), null, null, null));
            }
            else if (descriptor.ValueType == "Bool")
            {
                var raw = F?.GetValueOrDefault($"f_{id}_bool");
                if (!bool.TryParse(raw, out var flag))
                    continue;

                filters.Add(new AttributeFilter(descriptor.AttributeId, AttributeFilterKind.Bool, null, null, null, flag));
            }
        }

        var (sortBy, sortDir) = ResolveSortRequest();

        AttributeSort? sort = null;
        if (TryParseAttributeSort(sortBy, out var sortAttributeId) && descriptors.TryGetValue(sortAttributeId, out var sortDescriptor))
        {
            if (sortDescriptor.ValueType != "Decimal")
            {
                ModelState.AddModelError(string.Empty,
                    $"Сортировка возможна только по числовому атрибуту, «{sortDescriptor.Name}» — не числовой");
            }
            else
            {
                sort = new AttributeSort(sortAttributeId,
                    string.Equals(sortDir, "desc", StringComparison.OrdinalIgnoreCase));
            }
        }

        var page = await _mediator.Send(
            new GetCatalogProductsQuery(categoryId, 1, ProductsPreviewLimit, filters, sort), ct);

        TotalProducts = page.TotalCount;
        return page.Items;
    }

    private void ApplyFilters(IReadOnlyList<AttributeFilterDescriptor> descriptors)
    {
        AppliedFilters = new Dictionary<string, string?>();

        if (F is null)
            return;

        foreach (var descriptor in descriptors)
        {
            var id = descriptor.AttributeId;

            if (descriptor.ValueType == "Decimal")
            {
                var min = F.GetValueOrDefault($"f_{id}_min");
                var max = F.GetValueOrDefault($"f_{id}_max");
                if (!string.IsNullOrWhiteSpace(min)) AppliedFilters[$"f_{id}_min"] = min;
                if (!string.IsNullOrWhiteSpace(max)) AppliedFilters[$"f_{id}_max"] = max;
            }
            else if (descriptor.ValueType == "Text")
            {
                var value = F.GetValueOrDefault($"f_{id}");
                if (!string.IsNullOrWhiteSpace(value)) AppliedFilters[$"f_{id}"] = value;
            }
            else if (descriptor.ValueType == "Bool")
            {
                var raw = F.GetValueOrDefault($"f_{id}_bool");
                if (bool.TryParse(raw, out var flag)) AppliedFilters[$"f_{id}_bool"] = flag ? "true" : "false";
            }
        }
    }

    private decimal? GetNumber(string key)
    {
        var raw = F?.GetValueOrDefault(key);
        if (string.IsNullOrWhiteSpace(raw))
            return null;

        if (decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out var value))
            return value;

        ModelState.AddModelError(string.Empty, $"Значение фильтра «{raw}» должно быть числом");
        return null;
    }

    private (string? SortBy, string? SortDir) ResolveSortRequest()
    {
        if (!string.IsNullOrWhiteSpace(Sort))
        {
            var parts = Sort.Split(':', 2);
            if (parts.Length == 2)
                return (parts[0], parts[1]);
        }

        return (SortBy, SortDir);
    }

    private static bool TryParseAttributeSort(string? sortBy, out int attributeId)
    {
        attributeId = 0;

        if (string.IsNullOrWhiteSpace(sortBy))
            return false;

        if (sortBy.StartsWith("attr.", StringComparison.OrdinalIgnoreCase))
            return int.TryParse(sortBy.Substring("attr.".Length), out attributeId) && attributeId > 0;

        if (sortBy.StartsWith("f_", StringComparison.OrdinalIgnoreCase))
            return int.TryParse(sortBy.Substring("f_".Length), out attributeId) && attributeId > 0;

        return false;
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
