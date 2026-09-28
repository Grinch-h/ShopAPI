namespace ShopAPI.Domain.Categories;

public class CategoryAttributeLink
{
    public int CategoryId { get; private set; }
    public int AttributeId { get; private set; }

    private CategoryAttributeLink() { }

    internal CategoryAttributeLink(int attributeId)
    {
        AttributeId = attributeId;
    }
}