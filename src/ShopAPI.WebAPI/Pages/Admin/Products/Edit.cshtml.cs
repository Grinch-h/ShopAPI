using System.Globalization;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShopAPI.Application.Abstractions;
using ShopAPI.Application.Products.Commands.SetProductPrice;
using ShopAPI.Application.Products.Commands.SetProductQuantity;
using ShopAPI.Application.Products.Commands.UpdateProductBasicInfo;
using ShopAPI.Application.Products.Dtos;
using ShopAPI.Application.Products.Queries.GetProductById;
using ShopAPI.Domain.Interfaces.Services;

namespace ShopAPI.WebAPI.Pages.Admin.Products;

public class EditModel : AdminPageModel
{
    private readonly IMediator _mediator;
    private readonly IImageUrlBuilder _imageUrlBuilder;
    private readonly ITenantService _tenantService;

    public EditModel(
        IMediator mediator,
        IImageUrlBuilder imageUrlBuilder,
        ITenantService tenantService,
        ILogger<EditModel> logger)
        : base(logger)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        _imageUrlBuilder = imageUrlBuilder ?? throw new ArgumentNullException(nameof(imageUrlBuilder));
        _tenantService = tenantService ?? throw new ArgumentNullException(nameof(tenantService));
    }

    [BindProperty(SupportsGet = true, Name = "id")]
    public int Id { get; set; }

    [BindProperty]
    public BasicInput Basic { get; set; } = new();

    [BindProperty]
    public PriceInput Price { get; set; } = new();

    [BindProperty]
    public QuantityInput Quantity { get; set; } = new();

    public ProductDetailDto? Product { get; private set; }

    public bool ShowPrice { get; private set; }
    public bool ShowQuantity { get; private set; }

    public ImageUploaderModel MainImageUploader => new()
    {
        FieldName = "Basic.MainImageKey",
        CurrentKey = Basic.MainImageKey,
        CurrentUrl = string.IsNullOrWhiteSpace(Basic.MainImageKey)
            ? null
            : _imageUrlBuilder.BuildUrl(Basic.MainImageKey!),
        Label = "Главное изображение",
    };

    public Task<IActionResult> OnGetAsync(CancellationToken ct) => ExecuteAsync(async () =>
    {
        await LoadAsync(ct, applyToInputs: true);
        return Page();
    });

    public async Task<IActionResult> OnPostBasicAsync(CancellationToken ct)
    {
        var result = await ExecuteAsync(async () =>
        {
            await _mediator.Send(new UpdateProductBasicInfoCommand(
                Id,
                Basic.Name,
                string.IsNullOrWhiteSpace(Basic.MainImageKey) ? null : Basic.MainImageKey.Trim(),
                string.IsNullOrWhiteSpace(Basic.Description) ? null : Basic.Description.Trim(),
                Basic.IsActive,
                Basic.RowVersion), ct);

            TempData["Success"] = "Основные данные сохранены";

            return RedirectToPage("/Admin/Products/Edit", new { id = Id });
        });

        if (result is PageResult)
            await LoadAsync(ct, applyToInputs: false);

        return result;
    }

    public async Task<IActionResult> OnPostPriceAsync(CancellationToken ct)
    {
        MoneyInputDto? price = null;
        var isValid = true;

        var raw = Price.Amount?.Trim();

        if (!string.IsNullOrWhiteSpace(raw))
        {
            if (decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out var amount) && amount > 0)
            {
                var currency = string.IsNullOrWhiteSpace(Price.Currency)
                    ? "RUB"
                    : Price.Currency.Trim().ToUpperInvariant();

                price = new MoneyInputDto(amount, currency);
            }
            else
            {
                ModelState.AddModelError("Price.Amount", "Цена должна быть положительным числом");
                isValid = false;
            }
        }

        if (!isValid)
        {
            await LoadAsync(ct, applyToInputs: false);
            return Page();
        }

        var result = await ExecuteAsync(async () =>
        {
            await _mediator.Send(new SetProductPriceCommand(Id, price, Price.RowVersion), ct);

            TempData["Success"] = "Цена сохранена";

            return RedirectToPage("/Admin/Products/Edit", new { id = Id });
        });

        if (result is PageResult)
            await LoadAsync(ct, applyToInputs: false);

        return result;
    }

    public async Task<IActionResult> OnPostQuantityAsync(CancellationToken ct)
    {
        int? quantity = null;
        var isValid = true;

        var raw = Quantity.Value?.Trim();

        if (!string.IsNullOrWhiteSpace(raw))
        {
            if (int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed) && parsed >= 0)
                quantity = parsed;
            else
            {
                ModelState.AddModelError("Quantity.Value", "Количество должно быть целым неотрицательным числом");
                isValid = false;
            }
        }

        if (!isValid)
        {
            await LoadAsync(ct, applyToInputs: false);
            return Page();
        }

        var result = await ExecuteAsync(async () =>
        {
            await _mediator.Send(new SetProductQuantityCommand(Id, quantity, Quantity.RowVersion), ct);

            TempData["Success"] = "Количество сохранено";

            return RedirectToPage("/Admin/Products/Edit", new { id = Id });
        });

        if (result is PageResult)
            await LoadAsync(ct, applyToInputs: false);

        return result;
    }

    private async Task LoadAsync(CancellationToken ct, bool applyToInputs)
    {
        ViewData["Title"] = "Редактирование товара";

        ShowPrice = !await _tenantService.IsShowcaseAsync(ct);
        ShowQuantity = await _tenantService.IsQuantityTrackedAsync(ct);

        Product = await _mediator.Send(new GetProductByIdQuery(Id), ct);

        if (!applyToInputs)
            return;

        Basic = new BasicInput
        {
            Name = Product.Name,
            Description = Product.Description,
            IsActive = Product.IsActive,
            MainImageKey = _imageUrlBuilder.ToKey(Product.MainImageUrl ?? string.Empty),
            RowVersion = Product.RowVersion,
        };

        Price = new PriceInput
        {
            Amount = Product.PriceValue?.ToString("0.##", CultureInfo.InvariantCulture),
            Currency = Product.PriceCurrency ?? "RUB",
            RowVersion = Product.RowVersion,
        };

        Quantity = new QuantityInput
        {
            Value = Product.Quantity?.ToString(CultureInfo.InvariantCulture),
            RowVersion = Product.RowVersion,
        };
    }

    public class BasicInput
    {
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool IsActive { get; set; }

        public string? MainImageKey { get; set; }

        public uint RowVersion { get; set; }
    }

    public class PriceInput
    {
        public string? Amount { get; set; }

        public string? Currency { get; set; } = "RUB";

        public uint RowVersion { get; set; }
    }

    public class QuantityInput
    {
        public string? Value { get; set; }

        public uint RowVersion { get; set; }
    }
}
