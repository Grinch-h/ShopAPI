using ShopAPI.Domain.Shared.ValueObjects;

namespace ShopAPI.Domain.Products;

public class ProductImage
{
    public int Id { get; private set; }
    public Image Image { get; private set; }
    public int Order { get; private set; }

    private ProductImage()
    {
        Image = null!;
    }

    internal ProductImage(Image image, int order)
    {
        Image = image ?? throw new ArgumentNullException(nameof(image));
        Order = order;
    }

    internal void SetOrder(int order) => Order = order;
}