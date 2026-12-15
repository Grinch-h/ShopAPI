using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShopAPI.Application.Abstractions;
using ShopAPI.Application.Products.Commands.AddProductAdditionalImage;
using ShopAPI.Application.Products.Commands.RemoveProductAdditionalImage;
using ShopAPI.Application.Products.Commands.ReorderProductAdditionalImages;
using ShopAPI.Application.Products.Commands.SetProductMainImage;
using ShopAPI.Application.Products.Queries.GetProductById;
using ShopAPI.Domain.Shared.Exceptions;

namespace ShopAPI.WebAPI.Pages.Admin.Products;

public class ImagesModel : AdminPageModel
{
    private readonly IMediator _mediator;

    public ImagesModel(IMediator mediator, ILogger<ImagesModel> logger) : base(logger)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    }

    [BindProperty(SupportsGet = true, Name = "id")]
    public int Id { get; set; }

    [BindProperty]
    public uint RowVersion { get; set; }

    public ProductDetailDto? Product { get; private set; }

    public ImageUploaderModel MainUploader => new()
    {
        FieldName = "MainImageKey",
        CurrentKey = null,
        Label = "Новое главное изображение",
    };

    public ImageUploaderModel AddUploader => new()
    {
        FieldName = "ImageKey",
        CurrentKey = null,
        Label = "Дополнительное изображение",
    };

    public Task<IActionResult> OnGetAsync(CancellationToken ct) => ExecuteAsync(async () =>
    {
        await LoadAsync(ct);

        if (Product is not null)
            RowVersion = Product.RowVersion;

        return Page();
    });

    public async Task<IActionResult> OnPostSetMainAsync(string? mainImageKey, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(mainImageKey))
        {
            ModelState.AddModelError(string.Empty, "Выберите файл для загрузки");
            await LoadAsync(ct);
            return Page();
        }

        var result = await ExecuteAsync(async () =>
        {
            await _mediator.Send(new SetProductMainImageCommand(Id, mainImageKey.Trim(), RowVersion), ct);

            TempData["Success"] = "Главное изображение заменено";

            return RedirectToPage("/Admin/Products/Images", new { id = Id });
        });

        if (result is PageResult)
            await LoadAsync(ct);

        return result;
    }

    public async Task<IActionResult> OnPostRemoveMainAsync(CancellationToken ct)
    {
        var result = await ExecuteAsync(async () =>
        {
            await _mediator.Send(new SetProductMainImageCommand(Id, null, RowVersion), ct);

            TempData["Success"] = "Главное изображение удалено";

            return RedirectToPage("/Admin/Products/Images", new { id = Id });
        });

        if (result is PageResult)
            await LoadAsync(ct);

        return result;
    }

    public async Task<IActionResult> OnPostAddAsync(string? imageKey, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(imageKey))
        {
            ModelState.AddModelError(string.Empty, "Выберите файл для загрузки");
            await LoadAsync(ct);
            return Page();
        }

        var result = await ExecuteAsync(async () =>
        {
            await _mediator.Send(new AddProductAdditionalImageCommand(Id, imageKey.Trim(), RowVersion), ct);

            TempData["Success"] = "Изображение добавлено";

            return RedirectToPage("/Admin/Products/Images", new { id = Id });
        });

        if (result is PageResult)
            await LoadAsync(ct);

        return result;
    }

    public async Task<IActionResult> OnPostRemoveAsync(int imageId, CancellationToken ct)
    {
        var result = await ExecuteAsync(async () =>
        {
            await _mediator.Send(new RemoveProductAdditionalImageCommand(Id, imageId, RowVersion), ct);

            TempData["Success"] = "Изображение удалено";

            return RedirectToPage("/Admin/Products/Images", new { id = Id });
        });

        if (result is PageResult)
            await LoadAsync(ct);

        return result;
    }

    public Task<IActionResult> OnPostMoveUpAsync(int imageId, CancellationToken ct)
        => MoveAsync(imageId, -1, ct);

    public Task<IActionResult> OnPostMoveDownAsync(int imageId, CancellationToken ct)
        => MoveAsync(imageId, 1, ct);

    private async Task<IActionResult> MoveAsync(int imageId, int direction, CancellationToken ct)
    {
        var result = await ExecuteAsync(async () =>
        {
            var product = await _mediator.Send(new GetProductByIdQuery(Id), ct);

            var ordered = product.AdditionalImages
                .OrderBy(image => image.Order)
                .Select(image => image.Id)
                .ToList();

            var index = ordered.IndexOf(imageId);

            if (index < 0)
                throw new ScenarioException("Изображение не найдено", "Product.ImageNotFound");

            var target = index + direction;

            if (target < 0 || target >= ordered.Count)
                return RedirectToPage("/Admin/Products/Images", new { id = Id });

            (ordered[index], ordered[target]) = (ordered[target], ordered[index]);

            await _mediator.Send(new ReorderProductAdditionalImagesCommand(Id, ordered, RowVersion), ct);

            TempData["Success"] = "Порядок изображений сохранён";

            return RedirectToPage("/Admin/Products/Images", new { id = Id });
        });

        if (result is PageResult)
            await LoadAsync(ct);

        return result;
    }

    private async Task LoadAsync(CancellationToken ct)
    {
        ViewData["Title"] = "Изображения товара";
        Product = await _mediator.Send(new GetProductByIdQuery(Id), ct);
    }
}
