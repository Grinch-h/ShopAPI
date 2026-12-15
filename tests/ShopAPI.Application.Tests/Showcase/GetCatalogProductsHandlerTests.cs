using ShopAPI.Application.Products.Queries.GetCatalogProducts;
using ShopAPI.Application.Showcase.Filters;
using ShopAPI.Application.Showcase.Services;
using ShopAPI.Domain.Products;
using Xunit;

namespace ShopAPI.Application.Tests.Showcase;

public class GetCatalogProductsHandlerTests
{
    private static (GetCatalogProductsHandler Handler, ShowcaseProductRepository Products) Create()
    {
        var attributes = new ShowcaseAttributeRepository();
        attributes.Add(1, "Цвет", "Text");

        var categories = new ShowcaseCategoryRepository();
        categories.Add(1, "Категория", null, null, attributeIds: new[] { 1 });

        var products = new ShowcaseProductRepository();
        var catalog = new ShowcaseCatalogService(categories, attributes);
        var handler = new GetCatalogProductsHandler(
            products,
            new ShowcaseAttributeFilterRepository(products),
            new ShowcaseImageUrlBuilder(),
            catalog);

        return (handler, products);
    }

    [Fact]
    public async Task WithoutFilters_ReturnsBothActiveAndInactiveProducts()
    {
        var (handler, products) = Create();
        products.Add(10, "Активный", 1, isActive: true);
        products.Add(11, "Выключенный", 1, isActive: false);

        var result = await handler.Handle(new GetCatalogProductsQuery(1, 1, 20), CancellationToken.None);

        Assert.Equal(2, result.TotalCount);
        Assert.Contains(result.Items, i => i.Id == 10 && i.IsActive);
        Assert.Contains(result.Items, i => i.Id == 11 && !i.IsActive);
    }

    [Fact]
    public async Task Filter_AppliesToInactiveProductsToo()
    {
        var (handler, products) = Create();

        var active = products.Add(10, "Активный", 1, isActive: true);
        var inactive = products.Add(11, "Выключенный", 1, isActive: false);

        foreach (var product in new[] { active, inactive })
        {
            product.SyncAttributeValues(new[]
            {
                new AttributeValueSyncItem(1, Domain.Attributes.ValueObjects.AttributeValueType.Text, "Чёрный"),
            });
        }

        var result = await handler.Handle(
            new GetCatalogProductsQuery(
                1,
                1,
                20,
                new[] { new AttributeFilter(1, AttributeFilterKind.Text, "Чёрный", null, null, null) }),
            CancellationToken.None);

        Assert.Equal(2, result.TotalCount);
        Assert.Contains(result.Items, i => i.Id == 11 && !i.IsActive);
    }
}
