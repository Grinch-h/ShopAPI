namespace ShopAPI.Application.Showcase.Queries.GetActiveCatalog;

// Узел дерева активных категорий витрины.
// Категория попадает сюда только если активна она сама и все её предки:
// выключенная ветка вырезается целиком вместе с потомками.
public class ShowcaseCategoryNodeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? ImageUrl { get; set; }
    public List<ShowcaseCategoryNodeDto> Children { get; set; } = new();
    public bool IsLeaf => Children.Count == 0;
}
