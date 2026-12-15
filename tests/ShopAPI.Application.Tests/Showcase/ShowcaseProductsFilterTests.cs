using ShopAPI.Application.Showcase.Filters;
using ShopAPI.Application.Showcase.Queries.GetShowcaseProducts;
using ShopAPI.Application.Showcase.Services;
using Xunit;

namespace ShopAPI.Application.Tests.Showcase;

public class ShowcaseProductsFilterTests
{
    private static (GetShowcaseProductsHandler Handler, ShowcaseCategoryRepository Categories, ShowcaseProductRepository Products) Create()
    {
        var categories = new ShowcaseCategoryRepository();
        var products = new ShowcaseProductRepository();
        var attributes = new ShowcaseAttributeRepository();
        attributes.Add(2, "Цвет", "Text");
        attributes.Add(3, "Память", "Decimal", "ГБ");
        attributes.Add(4, "Зарядка", "Bool");
        var catalog = new ShowcaseCatalogService(categories, attributes);
        var handler = new GetShowcaseProductsHandler(
            products,
            new ShowcaseAttributeFilterRepository(products),
            new ShowcaseImageUrlBuilder(),
            new ShowcaseTenantService(),
            catalog);
        return (handler, categories, products);
    }

    private static Domain.Attributes.ValueObjects.AttributeValueType DecimalType => Domain.Attributes.ValueObjects.AttributeValueType.Decimal;
    private static Domain.Attributes.ValueObjects.AttributeValueType TextType => Domain.Attributes.ValueObjects.AttributeValueType.Text;
    private static Domain.Attributes.ValueObjects.AttributeValueType BoolType => Domain.Attributes.ValueObjects.AttributeValueType.Bool;

    private static void SetAttributes(Domain.Products.Product product, params (int Id, Domain.Attributes.ValueObjects.AttributeValueType Type, object? Value)[] values)
    {
        product.SyncAttributeValues(values
            .Select(v => new Domain.Products.AttributeValueSyncItem(v.Id, v.Type, v.Value))
            .ToList());
    }

    [Fact]
    public async Task DecimalFilter_ByBothBounds()
    {
        var (handler, categories, products) = Create();
        categories.Add(1, "Категория", null, null, attributeIds: new[] { 2, 3, 4 });
        var a = products.Add(10, "A 128", 1, true);
        var b = products.Add(11, "B 256", 1, true);
        var c = products.Add(12, "C 512", 1, true);
        SetAttributes(a, (3, DecimalType, 128m));
        SetAttributes(b, (3, DecimalType, 256m));
        SetAttributes(c, (3, DecimalType, 512m));

        var result = await handler.Handle(
            new GetShowcaseProductsQuery(1, 1, 20,
                new[] { new AttributeFilter(3, AttributeFilterKind.Decimal, null, 200m, 512m, null) }),
            CancellationToken.None);

        Assert.Equal(new[] { 11, 12 }, result.Items.Select(i => i.Id));
    }

    [Fact]
    public async Task DecimalFilter_OnlyMinOrOnlyMax()
    {
        var (handler, categories, products) = Create();
        categories.Add(1, "Категория", null, null, attributeIds: new[] { 2, 3, 4 });
        var a = products.Add(10, "A", 1, true);
        var b = products.Add(11, "B", 1, true);
        SetAttributes(a, (3, DecimalType, 128m));
        SetAttributes(b, (3, DecimalType, 512m));

        var onlyMin = await handler.Handle(
            new GetShowcaseProductsQuery(1, 1, 20,
                new[] { new AttributeFilter(3, AttributeFilterKind.Decimal, null, 256m, null, null) }),
            CancellationToken.None);
        var onlyMax = await handler.Handle(
            new GetShowcaseProductsQuery(1, 1, 20,
                new[] { new AttributeFilter(3, AttributeFilterKind.Decimal, null, null, 256m, null) }),
            CancellationToken.None);

        Assert.Equal(new[] { 11 }, onlyMin.Items.Select(i => i.Id));
        Assert.Equal(new[] { 10 }, onlyMax.Items.Select(i => i.Id));
    }

    [Fact]
    public async Task TextAndBoolAndSortFilters()
    {
        var (handler, categories, products) = Create();
        categories.Add(1, "Категория", null, null, attributeIds: new[] { 2, 3, 4 });
        var a = products.Add(10, "A", 1, true);
        var b = products.Add(11, "B", 1, true);
        var c = products.Add(12, "C", 1, true);
        SetAttributes(a, (2, TextType, "Чёрный"), (4, BoolType, true), (3, DecimalType, 128m));
        SetAttributes(b, (2, TextType, "Чёрный"), (4, BoolType, false), (3, DecimalType, 512m));
        SetAttributes(c, (2, TextType, "Титан"), (4, BoolType, true), (3, DecimalType, 256m));

        var byText = await handler.Handle(
            new GetShowcaseProductsQuery(1, 1, 20,
                new[] { new AttributeFilter(2, AttributeFilterKind.Text, "Чёрный", null, null, null) }),
            CancellationToken.None);
        var byBool = await handler.Handle(
            new GetShowcaseProductsQuery(1, 1, 20,
                new[] { new AttributeFilter(4, AttributeFilterKind.Bool, null, null, null, true) }),
            CancellationToken.None);
        var sorted = await handler.Handle(
            new GetShowcaseProductsQuery(1, 1, 20, null, new AttributeSort(3, Descending: true)),
            CancellationToken.None);

        Assert.Equal(new[] { 10, 11 }, byText.Items.Select(i => i.Id));
        Assert.Equal(new[] { 10, 12 }, byBool.Items.Select(i => i.Id));
        Assert.Equal(new[] { 11, 12, 10 }, sorted.Items.Select(i => i.Id));
    }
}
