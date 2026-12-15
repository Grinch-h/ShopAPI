using System.Globalization;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using ShopAPI.Application.Showcase.Filters;
using ShopAPI.Application.Showcase.Queries.GetActiveCatalog;
using ShopAPI.Application.Showcase.Queries.GetCategoryFilters;
using ShopAPI.Application.Showcase.Queries.GetShowcaseProductById;
using ShopAPI.Application.Showcase.Queries.GetShowcaseProducts;
using ShopAPI.Domain.Shared.Exceptions;

namespace ShopAPI.WebAPI.Controllers;

// Публичная витрина: наружу уходят только активные категории, товары и атрибуты
[ApiController]
[Route("api/catalog")]
[Produces("application/json")]
public class CatalogController : ControllerBase
{
    private readonly IMediator _mediator;

    public CatalogController(IMediator mediator)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    }

    // Дерево активных категорий
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ShowcaseCategoryNodeDto>>> GetCatalog(CancellationToken ct)
    {
        var tree = await _mediator.Send(new GetActiveCatalogQuery(), ct);
        return Ok(tree);
    }

    // Активные товары категории и её подкатегорий; page считается с единицы,
    // pageSize ограничен сотней. Фильтры передаются query-параметрами:
    // attr.{id}.min / .max — диапазон числа (можно только одну границу),
    // attr.{id} — точное строковое значение, attr.{id}.bool — true/false,
    // sortBy=attr.{id} + sortDir=asc|desc — сортировка по числовому атрибуту.
    [HttpGet("{categoryId:int}/products")]
    public async Task<ActionResult> GetProducts(
        int categoryId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? sortBy = null,
        [FromQuery] string? sortDir = null,
        CancellationToken ct = default)
    {
        var filters = ParseFilters(Request.Query);
        var sort = ParseSort(sortBy, sortDir);

        var result = await _mediator.Send(
            new GetShowcaseProductsQuery(categoryId, page, pageSize, filters, sort), ct);

        Response.Headers["X-Total-Count"] = result.TotalCount.ToString();

        return Ok(new
        {
            items = result.Items,
            page,
            pageSize,
            totalCount = result.TotalCount,
        });
    }

    // Описание доступных фильтров категории: строковые значения, диапазон чисел, true/false
    [HttpGet("{categoryId:int}/filters")]
    public async Task<ActionResult> GetFilters(int categoryId, CancellationToken ct)
    {
        var descriptors = await _mediator.Send(new GetCategoryFiltersQuery(categoryId), ct);
        return Ok(descriptors);
    }

    // Карточка активного товара из активной категории
    [HttpGet("/api/products/{productId:int}")]
    public async Task<ActionResult<ShowcaseProductDetailDto>> GetProduct(int productId, CancellationToken ct)
    {
        var product = await _mediator.Send(new GetShowcaseProductByIdQuery(productId), ct);
        return Ok(product);
    }

    private static IReadOnlyList<AttributeFilter> ParseFilters(IQueryCollection query)
    {
        var filters = new List<AttributeFilter>();

        foreach (var key in query.Keys)
        {
            if (!key.StartsWith("attr.", StringComparison.OrdinalIgnoreCase))
                continue;

            var parts = key.Split('.');

            if (parts.Length < 2 || parts.Length > 3
                || !int.TryParse(parts[1], out var attributeId)
                || attributeId <= 0)
            {
                throw new DomainException(
                    $"Некорректный параметр фильтра «{key}»",
                    "Filter.InvalidParameter");
            }

            var value = query[key].ToString();

            if (string.IsNullOrWhiteSpace(value))
                continue;

            if (parts.Length == 2)
            {
                filters.Add(new AttributeFilter(
                    attributeId,
                    AttributeFilterKind.Text,
                    value.Trim(),
                    null,
                    null,
                    null));
                continue;
            }

            var suffix = parts[2].ToLowerInvariant();

            if (suffix is "min" or "max")
            {
                if (!decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var number))
                    throw new DomainException(
                        $"Значение фильтра «{key}» должно быть числом",
                        "Filter.InvalidParameter");

                var existing = filters.FirstOrDefault(
                    f => f.AttributeId == attributeId && f.Kind == AttributeFilterKind.Decimal);

                var min = existing?.Min;
                var max = existing?.Max;

                if (suffix == "min")
                    min = number;
                else
                    max = number;

                if (existing is not null)
                    filters.Remove(existing);

                filters.Add(new AttributeFilter(
                    attributeId,
                    AttributeFilterKind.Decimal,
                    null,
                    min,
                    max,
                    null));
            }
            else if (suffix == "bool")
            {
                if (!bool.TryParse(value, out var flag))
                    throw new DomainException(
                        $"Значение фильтра «{key}» должно быть true или false",
                        "Filter.InvalidParameter");

                filters.Add(new AttributeFilter(attributeId, AttributeFilterKind.Bool, null, null, null, flag));
            }
            else
            {
                throw new DomainException(
                    $"Неизвестный параметр фильтра «{key}»",
                    "Filter.InvalidParameter");
            }
        }

        return filters;
    }

    private static AttributeSort? ParseSort(string? sortBy, string? sortDir)
    {
        if (string.IsNullOrWhiteSpace(sortBy))
            return null;

        if (!sortBy.StartsWith("attr.", StringComparison.OrdinalIgnoreCase)
            || !int.TryParse(sortBy.Substring("attr.".Length), out var attributeId)
            || attributeId <= 0)
        {
            throw new DomainException(
                "sortBy должен иметь вид attr.{id}",
                "Filter.InvalidParameter");
        }

        var descending = sortDir?.ToLowerInvariant() switch
        {
            null or "" or "asc" => false,
            "desc" => true,
            _ => throw new DomainException(
                "sortDir должен быть asc или desc",
                "Filter.InvalidParameter"),
        };

        return new AttributeSort(attributeId, descending);
    }
}
