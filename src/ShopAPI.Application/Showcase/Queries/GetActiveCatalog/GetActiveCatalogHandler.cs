using MediatR;
using ShopAPI.Application.Abstractions;
using ShopAPI.Domain.Interfaces.Repositories;

namespace ShopAPI.Application.Showcase.Queries.GetActiveCatalog;

public class GetActiveCatalogHandler
    : IRequestHandler<GetActiveCatalogQuery, IReadOnlyList<ShowcaseCategoryNodeDto>>
{
    private readonly ICategoryRepository _categories;
    private readonly IImageUrlBuilder _imageUrlBuilder;

    public GetActiveCatalogHandler(
        ICategoryRepository categories,
        IImageUrlBuilder imageUrlBuilder)
    {
        _categories = categories ?? throw new ArgumentNullException(nameof(categories));
        _imageUrlBuilder = imageUrlBuilder ?? throw new ArgumentNullException(nameof(imageUrlBuilder));
    }

    public async Task<IReadOnlyList<ShowcaseCategoryNodeDto>> Handle(
        GetActiveCatalogQuery request,
        CancellationToken ct)
    {
        var all = (await _categories.GetAllAsync(ct)).OrderBy(c => c.Id).ToList();

        if (all.Count == 0)
            return Array.Empty<ShowcaseCategoryNodeDto>();

        var active = new HashSet<int>();
        var nodes = new Dictionary<int, ShowcaseCategoryNodeDto>();

        // Предки всегда обрабатываются раньше потомков (Id и ParentPath растут сверху вниз).
        foreach (var category in all)
        {
            if (!category.IsActive)
                continue;

            if (!category.ParentPath.All(active.Contains))
                continue;

            active.Add(category.Id);

            nodes[category.Id] = new ShowcaseCategoryNodeDto
            {
                Id = category.Id,
                Name = category.Name.Value,
                ImageUrl = category.Image is not null
                    ? _imageUrlBuilder.BuildUrl(category.Image.Value)
                    : null,
            };
        }

        var roots = new List<ShowcaseCategoryNodeDto>();

        foreach (var category in all)
        {
            if (!active.Contains(category.Id))
                continue;

            if (category.ParentCategoryId is null)
                roots.Add(nodes[category.Id]);
            else
                nodes[category.ParentCategoryId.Value].Children.Add(nodes[category.Id]);
        }

        return roots;
    }
}
