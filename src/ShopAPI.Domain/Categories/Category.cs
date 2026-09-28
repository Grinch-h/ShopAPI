using ShopAPI.Domain.Categories.ValueObjects;
using ShopAPI.Domain.Shared.Exceptions;
using ShopAPI.Domain.Shared.ValueObjects;

namespace ShopAPI.Domain.Categories;

public class Category
{
    public int Id { get; private set; }
    public CategoryName Name { get; private set; }
    public Image? Image { get; private set; }
    public bool IsActive { get; private set; } = true;
    public int? ParentCategoryId { get; private set; }
    public uint RowVersion { get; private set; }

    private readonly List<int> _parentPath = new();
    public IReadOnlyList<int> ParentPath => _parentPath.AsReadOnly();

    private readonly List<CategoryAttributeLink> _attributeLinks = new();
    public IReadOnlyList<int> AttributeIds => _attributeLinks.Select(l => l.AttributeId).ToList();

    internal IReadOnlyList<CategoryAttributeLink> AttributeLinks => _attributeLinks.AsReadOnly();

    private Category()
    {
        Name = null!;
    }

    internal Category(
        CategoryName name,
        Image? image,
        bool isActive,
        int? parentCategoryId,
        IEnumerable<int>? parentPath,
        IEnumerable<int>? attributeIds)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Image = image;
        IsActive = isActive;
        ParentCategoryId = parentCategoryId;

        if (parentPath is not null)
            _parentPath.AddRange(parentPath);

        if (attributeIds is not null)
            foreach (var id in attributeIds)
                _attributeLinks.Add(new CategoryAttributeLink(id));
    }

    internal static Category Create(
        string name,
        string? imageUrl,
        bool isActive,
        int? parentCategoryId,
        IEnumerable<int>? parentPath,
        IEnumerable<int>? attributeIds)
    {
        var categoryName = new CategoryName(name);
        var image = imageUrl is not null ? new Image(imageUrl) : null;

        return new Category(categoryName, image, isActive, parentCategoryId, parentPath, attributeIds);
    }

    public void Rename(CategoryName name)
    {
        if (name is null) throw new ArgumentNullException(nameof(name));
        if (Name.Equals(name)) return;

        Name = name;
    }

    public void SetImage(Image image)
    {
        if (image is null) throw new ArgumentNullException(nameof(image));
        if (Image is not null && Image.Equals(image)) return;

        Image = image;
    }

    public void RemoveImage()
    {
        if (Image is null) return;

        Image = null;
    }

    public void Activate()
    {
        if (IsActive) return;
        IsActive = true;
    }

    public void Deactivate()
    {
        if (!IsActive) return;
        IsActive = false;
    }

    public void Toggle()
    {
        IsActive = !IsActive;
    }

    internal void AddAttribute(int attributeId)
    {
        if (attributeId <= 0)
            throw new DomainException("AttributeId должен быть положительным", "Category.InvalidAttributeId");

        if (_attributeLinks.Any(l => l.AttributeId == attributeId))
            throw new DomainException("Атрибут уже добавлен к категории", "Category.AttributeAlreadyExists");

        _attributeLinks.Add(new CategoryAttributeLink(attributeId));
    }

    internal void RemoveAttribute(int attributeId)
    {
        var link = _attributeLinks.FirstOrDefault(l => l.AttributeId == attributeId);
        if (link is null)
            throw new DomainException("Атрибут не найден у категории", "Category.AttributeNotFound");

        _attributeLinks.Remove(link);
    }

    internal void SyncAttributes(IReadOnlyList<int> newAttributeIds)
    {
        if (newAttributeIds is null)
            throw new ArgumentNullException(nameof(newAttributeIds));

        if (newAttributeIds.Any(id => id <= 0))
            throw new DomainException("AttributeId должен быть положительным", "Category.InvalidAttributeId");

        if (newAttributeIds.Distinct().Count() != newAttributeIds.Count)
            throw new DomainException("Список атрибутов содержит дубликаты", "Category.DuplicateAttributeSync");

        _attributeLinks.Clear();
        foreach (var id in newAttributeIds)
            _attributeLinks.Add(new CategoryAttributeLink(id));
    }
}