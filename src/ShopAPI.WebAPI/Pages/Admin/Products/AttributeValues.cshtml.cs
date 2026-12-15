using System.Globalization;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShopAPI.Application.Categories.Queries.GetCategoryAttributeIds;
using ShopAPI.Application.Products.Commands.ReplaceProductAttributeValues;
using ShopAPI.Application.Products.Dtos;
using ShopAPI.Application.Products.Queries.GetProductById;

namespace ShopAPI.WebAPI.Pages.Admin.Products;

public class AttributeValuesModel : AdminPageModel
{
    private readonly IMediator _mediator;

    public AttributeValuesModel(IMediator mediator, ILogger<AttributeValuesModel> logger) : base(logger)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    }

    [BindProperty(SupportsGet = true, Name = "id")]
    public int Id { get; set; }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public ProductDetailDto? Product { get; private set; }

    public IReadOnlyList<AttributeRow> Rows { get; private set; } = Array.Empty<AttributeRow>();

    public Task<IActionResult> OnGetAsync(CancellationToken ct) => ExecuteAsync(async () =>
    {
        await LoadAsync(ct, applyPosted: false);

        if (Product is not null)
            Input.RowVersion = Product.RowVersion;

        return Page();
    });

    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        var values = new List<AttributeValueInputDto>();
        var isValid = true;

        foreach (var value in Input.Values)
        {
            string? text = null;
            decimal? decimalValue = null;
            bool? boolValue = null;

            switch (value.ValueType)
            {
                case "Text":
                    text = string.IsNullOrWhiteSpace(value.Text) ? null : value.Text.Trim();
                    break;

                case "Decimal":
                    if (!string.IsNullOrWhiteSpace(value.Decimal))
                    {
                        if (decimal.TryParse(value.Decimal, NumberStyles.Number, CultureInfo.InvariantCulture, out var parsed))
                            decimalValue = parsed;
                        else
                        {
                            ModelState.AddModelError(string.Empty, "Некорректное числовое значение в атрибутах");
                            isValid = false;
                        }
                    }
                    break;

                case "Bool":
                    if (bool.TryParse(value.Bool, out var flag))
                        boolValue = flag;
                    break;
            }

            values.Add(new AttributeValueInputDto(value.AttributeId, value.ValueType, text, decimalValue, boolValue));
        }

        if (!isValid)
        {
            await LoadAsync(ct, applyPosted: true);
            return Page();
        }

        var result = await ExecuteAsync(async () =>
        {
            await _mediator.Send(new ReplaceProductAttributeValuesCommand(Id, values, Input.RowVersion), ct);

            TempData["Success"] = "Значения атрибутов сохранены";

            return RedirectToPage("/Admin/Products/AttributeValues", new { id = Id });
        });

        if (result is PageResult)
            await LoadAsync(ct, applyPosted: true);

        return result;
    }

    private async Task LoadAsync(CancellationToken ct, bool applyPosted)
    {
        ViewData["Title"] = "Значения атрибутов";

        Product = await _mediator.Send(new GetProductByIdQuery(Id), ct);
        var attributes = await _mediator.Send(new GetCategoryAttributeIdsQuery(Product.CategoryId), ct);

        var current = Product.AttributeValues.ToDictionary(v => v.AttributeId);
        var rows = new List<AttributeRow>(attributes.Count);

        foreach (var attribute in attributes)
        {
            current.TryGetValue(attribute.Id, out var value);

            rows.Add(new AttributeRow(
                attribute.Id,
                attribute.Name,
                attribute.ValueType,
                attribute.Unit,
                attribute.IsActive,
                value?.TextValue,
                value?.DecimalValue?.ToString(CultureInfo.InvariantCulture),
                value?.BoolValue?.ToString().ToLowerInvariant()));
        }

        if (applyPosted && Input.Values.Count > 0)
        {
            for (var index = 0; index < rows.Count; index++)
            {
                var posted = Input.Values.FirstOrDefault(v => v.AttributeId == rows[index].AttributeId);

                if (posted is not null)
                    rows[index] = rows[index] with { Text = posted.Text, Decimal = posted.Decimal, Bool = posted.Bool };
            }
        }

        Rows = rows;
    }

    public record AttributeRow(
        int AttributeId,
        string Name,
        string ValueType,
        string? Unit,
        bool IsActive,
        string? Text,
        string? Decimal,
        string? Bool);

    public class InputModel
    {
        public List<ValueInput> Values { get; set; } = new();

        public uint RowVersion { get; set; }
    }

    public class ValueInput
    {
        public int AttributeId { get; set; }

        public string ValueType { get; set; } = "Text";

        public string? Text { get; set; }

        public string? Decimal { get; set; }

        public string? Bool { get; set; }
    }
}
