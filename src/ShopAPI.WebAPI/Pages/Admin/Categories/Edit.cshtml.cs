using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShopAPI.Application.Abstractions;
using ShopAPI.Application.Categories.Commands.UpdateCategoryBasicInfo;
using ShopAPI.Application.Categories.Queries.GetCategoryById;

namespace ShopAPI.WebAPI.Pages.Admin.Categories;

public class EditModel : AdminPageModel
{
    private readonly IMediator _mediator;
    private readonly IImageUrlBuilder _imageUrlBuilder;

    public EditModel(
        IMediator mediator,
        IImageUrlBuilder imageUrlBuilder,
        ILogger<EditModel> logger)
        : base(logger)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        _imageUrlBuilder = imageUrlBuilder ?? throw new ArgumentNullException(nameof(imageUrlBuilder));
    }

    [BindProperty(SupportsGet = true, Name = "id")]
    public int Id { get; set; }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public CategoryDetailDto? Category { get; private set; }

    public string ParentDisplay => Category?.ParentCategoryId is null
        ? "— Корневая —"
        : Category.Breadcrumbs.Count > 1
            ? Category.Breadcrumbs[^2].Name
            : $"#{Category.ParentCategoryId}";

    public ImageUploaderModel ImageUploader => new()
    {
        FieldName = "Input.ImageKey",
        CurrentKey = Input.ImageKey,
        CurrentUrl = string.IsNullOrWhiteSpace(Input.ImageKey)
            ? null
            : _imageUrlBuilder.BuildUrl(Input.ImageKey!),
        Label = "Изображение",
    };

    public Task<IActionResult> OnGetAsync(CancellationToken ct) => ExecuteAsync(async () =>
    {
        var category = await _mediator.Send(new GetCategoryByIdQuery(Id), ct);

        Category = category;
        Input = new InputModel
        {
            Name = category.Name,
            IsActive = category.IsActive,
            ImageKey = _imageUrlBuilder.ToKey(category.ImageUrl ?? string.Empty),
            RowVersion = category.RowVersion,
        };

        ViewData["Title"] = "Редактирование категории";

        return Page();
    });

    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        ViewData["Title"] = "Редактирование категории";

        var result = await ExecuteAsync(async () =>
        {
            await _mediator.Send(new UpdateCategoryBasicInfoCommand(
                Id,
                Input.Name,
                string.IsNullOrWhiteSpace(Input.ImageKey) ? null : Input.ImageKey,
                Input.IsActive,
                Input.RowVersion), ct);

            TempData["Success"] = $"Категория «{Input.Name.Trim()}» сохранена";

            return RedirectToPage("/Admin/Categories/Index");
        });

        if (result is PageResult)
            await LoadAsync(ct);

        return result;
    }

    private async Task LoadAsync(CancellationToken ct)
        => Category = await _mediator.Send(new GetCategoryByIdQuery(Id), ct);

    public class InputModel
    {
        public string Name { get; set; } = string.Empty;

        public string? ImageKey { get; set; }

        public bool IsActive { get; set; }

        public uint RowVersion { get; set; }
    }
}
