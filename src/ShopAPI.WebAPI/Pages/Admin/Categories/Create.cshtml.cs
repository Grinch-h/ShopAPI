using System.Text.Json;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShopAPI.Application.Abstractions;
using ShopAPI.Application.Attributes.Queries.GetAllAttributes;
using ShopAPI.Application.Attributes.Queries.GetAttributesList;
using ShopAPI.Application.Categories.Commands.CreateCategory;
using ShopAPI.Application.Categories.Queries.GetCategoryTree;

namespace ShopAPI.WebAPI.Pages.Admin.Categories;

public class CreateModel : AdminPageModel
{
    private readonly IMediator _mediator;
    private readonly IImageUrlBuilder _imageUrlBuilder;

    public CreateModel(IMediator mediator, IImageUrlBuilder imageUrlBuilder, ILogger<CreateModel> logger)
        : base(logger)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        _imageUrlBuilder = imageUrlBuilder ?? throw new ArgumentNullException(nameof(imageUrlBuilder));
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public IReadOnlyList<ParentOption> Parents { get; private set; } = Array.Empty<ParentOption>();
    public IReadOnlyList<AttributeListItemDto> Attributes { get; private set; } = Array.Empty<AttributeListItemDto>();

    // Карта «id родителя → id уже унаследованных атрибутов» — на клиенте по ней
    // блокируем повторный выбор атрибута в ветке
    public string InheritedByParentJson { get; private set; } = "{}";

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
        await LoadLookupsAsync(ct);
        return Page();
    });

    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        var result = await ExecuteAsync(async () =>
        {
            await _mediator.Send(new CreateCategoryCommand(
                Input.Name,
                string.IsNullOrWhiteSpace(Input.ImageKey) ? null : Input.ImageKey,
                Input.IsActive,
                Input.ParentCategoryId,
                Input.AttributeIds), ct);

            TempData["Success"] = $"Категория «{Input.Name.Trim()}» создана";

            return RedirectToPage("/Admin/Categories/Index");
        });

        if (result is PageResult)
            await LoadLookupsAsync(ct);

        return result;
    }

    private async Task LoadLookupsAsync(CancellationToken ct)
    {
        ViewData["Title"] = "Новая категория";

        var tree = await _mediator.Send(new GetCategoryTreeQuery(), ct);
        var (parents, inherited) = Walk(tree, depth: 1, inherited: new HashSet<int>());

        Parents = parents;
        InheritedByParentJson = JsonSerializer.Serialize(inherited);

        var attributes = await _mediator.Send(new GetAllAttributesQuery(), ct);
        Attributes = attributes;
    }

    private static (List<ParentOption> Options, Dictionary<int, int[]> Inherited) Walk(
        IEnumerable<CategoryTreeNodeDto> nodes,
        int depth,
        HashSet<int> inherited)
    {
        var options = new List<ParentOption>();
        var map = new Dictionary<int, int[]>();

        foreach (var node in nodes)
        {
            var current = new HashSet<int>(inherited);
            current.UnionWith(node.AttributeIds);

            // Родителем может быть любая категория (даже с детьми) — важно лишь,
            // чтобы у неё не было товаров (это проверяет домен) и хватало глубины:
            // ребёнок окажется на depth + 1, максимум — 10 уровней.
            if (depth <= 9)
                options.Add(new ParentOption(node.Id, node.Name, depth));

            map[node.Id] = current.ToArray();

            var (childOptions, childMap) = Walk(node.Children, depth + 1, current);
            options.AddRange(childOptions);

            foreach (var pair in childMap)
                map[pair.Key] = pair.Value;
        }

        return (options, map);
    }

    public record ParentOption(int Id, string Name, int Depth);

    public class InputModel
    {
        public string Name { get; set; } = string.Empty;

        public string? ImageKey { get; set; }

        public bool IsActive { get; set; } = true;

        public int? ParentCategoryId { get; set; }

        public List<int> AttributeIds { get; set; } = new();
    }
}
