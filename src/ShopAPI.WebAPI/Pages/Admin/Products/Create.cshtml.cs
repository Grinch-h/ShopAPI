using System.Globalization;
using System.Text.Json;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShopAPI.Application.Abstractions;
using ShopAPI.Application.Attributes.Queries.GetAllAttributes;
using ShopAPI.Application.Attributes.Queries.GetAttributesList;
using ShopAPI.Application.Categories.Queries.GetCategoryTree;
using ShopAPI.Application.Products.Commands.CreateProductCommand;
using ShopAPI.Application.Products.Dtos;
using ShopAPI.Domain.Interfaces.Services;

namespace ShopAPI.WebAPI.Pages.Admin.Products;

public class CreateModel : AdminPageModel
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly IMediator _mediator;
    private readonly IImageUrlBuilder _imageUrlBuilder;
    private readonly ITenantService _tenantService;

    public CreateModel(
        IMediator mediator,
        IImageUrlBuilder imageUrlBuilder,
        ITenantService tenantService,
        ILogger<CreateModel> logger)
        : base(logger)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        _imageUrlBuilder = imageUrlBuilder ?? throw new ArgumentNullException(nameof(imageUrlBuilder));
        _tenantService = tenantService ?? throw new ArgumentNullException(nameof(tenantService));
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public bool ShowPrice { get; private set; }
    public bool ShowQuantity { get; private set; }

    public IReadOnlyList<CategoryOption> Categories { get; private set; } = Array.Empty<CategoryOption>();

    // Карта «id категории → обязательные атрибуты её дерева» — по ней клиент
    // рисует поля значений при выборе категории
    public string CategoryAttributesJson { get; private set; } = "{}";

    // Значения, которые пользователь уже отправил, — восстанавливаем форму после ошибки
    public string InitialValuesJson { get; private set; } = "[]";

    public ImageUploaderModel MainImageUploader => new()
    {
        FieldName = "Input.MainImageKey",
        CurrentKey = Input.MainImageKey,
        CurrentUrl = string.IsNullOrWhiteSpace(Input.MainImageKey)
            ? null
            : _imageUrlBuilder.BuildUrl(Input.MainImageKey!),
        Label = "Главное изображение",
    };

    public ImageUploaderModel AdditionalImageUploader => new()
    {
        FieldName = "Input.AdditionalImageKeys",
        CurrentKey = null,
        Label = "Дополнительное изображение",
    };

    public Task<IActionResult> OnGetAsync(CancellationToken ct) => ExecuteAsync(async () =>
    {
        await LoadLookupsAsync(ct);
        return Page();
    });

    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        // Флаги магазина нужны до разбора полей: от них зависит, что вообще отправлять.
        ShowPrice = !await _tenantService.IsShowcaseAsync(ct);
        ShowQuantity = await _tenantService.IsQuantityTrackedAsync(ct);

        var attributeValues = new List<AttributeValueInputDto>();

        var isValid = TryParsePrice(out var price)
                      & TryParseQuantity(out var quantity)
                      & TryParseAttributes(attributeValues)
                      & ValidateCategory();

        if (!isValid)
        {
            await LoadLookupsAsync(ct);
            return Page();
        }

        var additionalKeys = Input.AdditionalImageKeys
            .Where(key => !string.IsNullOrWhiteSpace(key))
            .Select(key => key.Trim())
            .ToList();

        var result = await ExecuteAsync(async () =>
        {
            await _mediator.Send(new CreateProductCommand(
                Input.Name,
                Input.CategoryId,
                price,
                quantity,
                string.IsNullOrWhiteSpace(Input.MainImageKey) ? null : Input.MainImageKey.Trim(),
                additionalKeys.Count == 0 ? null : additionalKeys,
                string.IsNullOrWhiteSpace(Input.Description) ? null : Input.Description.Trim(),
                Input.IsActive,
                attributeValues.Count == 0 ? null : attributeValues), ct);

            TempData["Success"] = $"Товар «{Input.Name.Trim()}» создан";

            return RedirectToPage("/Admin/Products/Index");
        });

        if (result is PageResult)
            await LoadLookupsAsync(ct);

        return result;
    }

    private bool ValidateCategory()
    {
        if (Input.CategoryId > 0)
            return true;

        ModelState.AddModelError("Input.CategoryId", "Выберите категорию");
        return false;
    }

    private bool TryParsePrice(out MoneyInputDto? price)
    {
        price = null;

        if (!ShowPrice)
            return true;

        var raw = Input.PriceAmount?.Trim();

        if (string.IsNullOrWhiteSpace(raw))
        {
            ModelState.AddModelError("Input.PriceAmount", "В режиме продажи цена обязательна");
            return false;
        }

        if (!decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out var amount) || amount <= 0)
        {
            ModelState.AddModelError("Input.PriceAmount", "Цена должна быть положительным числом");
            return false;
        }

        var currency = string.IsNullOrWhiteSpace(Input.PriceCurrency)
            ? "RUB"
            : Input.PriceCurrency.Trim().ToUpperInvariant();

        price = new MoneyInputDto(amount, currency);
        return true;
    }

    private bool TryParseQuantity(out int? quantity)
    {
        quantity = null;

        if (!ShowQuantity)
            return true;

        var raw = Input.Quantity?.Trim();

        if (string.IsNullOrWhiteSpace(raw))
        {
            ModelState.AddModelError("Input.Quantity", "Учёт количества включён: укажите количество");
            return false;
        }

        if (!int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed) || parsed < 0)
        {
            ModelState.AddModelError("Input.Quantity", "Количество должно быть целым неотрицательным числом");
            return false;
        }

        quantity = parsed;
        return true;
    }

    private bool TryParseAttributes(List<AttributeValueInputDto> result)
    {
        var isValid = true;

        foreach (var value in Input.AttributeValues)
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
                        {
                            decimalValue = parsed;
                        }
                        else
                        {
                            ModelState.AddModelError(string.Empty, "Некорректное числовое значение в атрибутах товара");
                            isValid = false;
                        }
                    }
                    break;

                case "Bool":
                    if (bool.TryParse(value.Bool, out var flag))
                        boolValue = flag;
                    break;
            }

            result.Add(new AttributeValueInputDto(value.AttributeId, value.ValueType, text, decimalValue, boolValue));
        }

        return isValid;
    }

    private async Task LoadLookupsAsync(CancellationToken ct)
    {
        ViewData["Title"] = "Новый товар";

        ShowPrice = !await _tenantService.IsShowcaseAsync(ct);
        ShowQuantity = await _tenantService.IsQuantityTrackedAsync(ct);

        var tree = await _mediator.Send(new GetCategoryTreeQuery(), ct);
        var attributes = await _mediator.Send(new GetAllAttributesQuery(), ct);
        var attributesById = attributes.ToDictionary(a => a.Id);

        var (categories, map) = Walk(tree, depth: 1, new HashSet<int>(), attributesById);

        Categories = categories;
        CategoryAttributesJson = JsonSerializer.Serialize(map, JsonOptions);

        InitialValuesJson = JsonSerializer.Serialize(
            Input.AttributeValues.Select(v => new
            {
                attributeId = v.AttributeId,
                textValue = v.Text,
                decimalValue = v.Decimal,
                boolValue = v.Bool,
            }),
            JsonOptions);
    }

    private static (List<CategoryOption> Options, Dictionary<int, List<AttributeInfo>> Map) Walk(
        IEnumerable<CategoryTreeNodeDto> nodes,
        int depth,
        HashSet<int> inherited,
        IReadOnlyDictionary<int, AttributeListItemDto> attributesById)
    {
        var options = new List<CategoryOption>();
        var map = new Dictionary<int, List<AttributeInfo>>();

        foreach (var node in nodes)
        {
            var current = new HashSet<int>(inherited);
            current.UnionWith(node.AttributeIds);

            map[node.Id] = current
                .Where(attributesById.ContainsKey)
                .Select(id => attributesById[id])
                .OrderBy(a => a.Name)
                .Select(a => new AttributeInfo(a.Id, a.Name, a.ValueType, a.Unit, a.IsActive))
                .ToList();

            // Товар вешается только на листовую категорию.
            if (node.Children.Count == 0)
                options.Add(new CategoryOption(node.Id, node.Name, depth));

            var (childOptions, childMap) = Walk(node.Children, depth + 1, current, attributesById);
            options.AddRange(childOptions);

            foreach (var pair in childMap)
                map[pair.Key] = pair.Value;
        }

        return (options, map);
    }

    public record CategoryOption(int Id, string Name, int Depth);

    public record AttributeInfo(int Id, string Name, string ValueType, string? Unit, bool IsActive);

    public class InputModel
    {
        public string Name { get; set; } = string.Empty;

        public int CategoryId { get; set; }

        public string? PriceAmount { get; set; }

        public string? PriceCurrency { get; set; } = "RUB";

        public string? Quantity { get; set; }

        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public string? MainImageKey { get; set; }

        public List<string> AdditionalImageKeys { get; set; } = new();

        public List<AttributeValueInput> AttributeValues { get; set; } = new();
    }

    public class AttributeValueInput
    {
        public int AttributeId { get; set; }

        public string ValueType { get; set; } = "Text";

        public string? Text { get; set; }

        public string? Decimal { get; set; }

        public string? Bool { get; set; }
    }
}
