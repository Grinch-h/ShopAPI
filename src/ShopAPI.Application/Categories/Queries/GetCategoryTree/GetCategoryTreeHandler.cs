using MediatR;
using ShopAPI.Application.Abstractions;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Shared.Exceptions;

namespace ShopAPI.Application.Categories.Queries.GetCategoryTree;

public class GetCategoryTreeHandler
    : IRequestHandler<GetCategoryTreeQuery, IReadOnlyList<CategoryTreeNodeDto>>
{
    private readonly ICategoryRepository _categories;
    private readonly IImageUrlBuilder _imageUrlBuilder;

    public GetCategoryTreeHandler(
        ICategoryRepository categories,
        IImageUrlBuilder imageUrlBuilder)
    {
        _categories = categories ?? throw new ArgumentNullException(nameof(categories));
        _imageUrlBuilder = imageUrlBuilder ?? throw new ArgumentNullException(nameof(imageUrlBuilder));
    }

    public async Task<IReadOnlyList<CategoryTreeNodeDto>> Handle(
        GetCategoryTreeQuery request,
        CancellationToken ct)
    {
        var all = await _categories.GetAllAsync(ct);

        if (all.Count == 0)
            return Array.Empty<CategoryTreeNodeDto>();

        var nodes = all.ToDictionary(
            c => c.Id,
            c => new CategoryTreeNodeDto
            {
                Id = c.Id,
                Name = c.Name.Value,
                ImageUrl = c.Image is not null
                    ? _imageUrlBuilder.BuildUrl(c.Image.Value)
                    : null,
                IsActive = c.IsActive,
                ParentCategoryId = c.ParentCategoryId,
                AttributeIds = c.AttributeIds.ToList()
            });

        var roots = new List<CategoryTreeNodeDto>();

        foreach (var category in all)
        {
            var node = nodes[category.Id];

            if (category.ParentCategoryId is null)
            {
                roots.Add(node);
            }
            else if (nodes.TryGetValue(category.ParentCategoryId.Value, out var parent))
            {
                parent.Children.Add(node);
            }
            else
            {
                throw new TechnicalException(
                    $"Категория {category.Id} ссылается на несуществующего родителя {category.ParentCategoryId}",
                    "Category.OrphanedCategory");
            }
        }

        return roots;
    }
}