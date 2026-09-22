namespace ShopAPI.Application.Categories.Queries.GetCategoryTree;

public class CategoryTreeNodeDto
{
    public int Id { get; init; }
    public string Name { get; init; } = null!;
    public string? ImageUrl { get; init; }
    public bool IsActive { get; init; }
    public int? ParentCategoryId { get; init; }
    public IReadOnlyList<int> AttributeIds { get; init; } = Array.Empty<int>();
    public List<CategoryTreeNodeDto> Children { get; init; } = new();
}