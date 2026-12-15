using ShopAPI.Application.Showcase.Queries.GetShowcaseProductById;
using ShopAPI.Application.Showcase.Queries.GetShowcaseProducts;
using ShopAPI.Application.Showcase.Services;
using ShopAPI.Domain.Attributes;
using ShopAPI.Domain.Shared.Exceptions;
using Xunit;

namespace ShopAPI.Application.Tests.Showcase;

public class GetShowcaseProductsHandlerTests
{
    private static (GetShowcaseProductsHandler Handler, ShowcaseCategoryRepository Categories, ShowcaseProductRepository Products) Create()
    {
        var categories = new ShowcaseCategoryRepository();
        var products = new ShowcaseProductRepository();
        var attributes = new ShowcaseAttributeRepository();
        var catalog = new ShowcaseCatalogService(categories, attributes);
        var handler = new GetShowcaseProductsHandler(
            products,
            new ShowcaseAttributeFilterRepository(products),
            new ShowcaseImageUrlBuilder(),
            new ShowcaseTenantService(),
            catalog);
        return (handler, categories, products);
    }

    [Fact]
    public async Task ReturnsActiveProductsOfCategoryAndVisibleSubcategories()
    {
        var (handler, categories, products) = Create();
        categories.Add(1, "Электроника", null, null);
        categories.Add(2, "Смартфоны", 1, new[] { 1 });
        categories.Add(3, "Apple", 2, new[] { 1, 2 });
        categories.Add(4, "Выключенная", 1, new[] { 1 }, isActive: false);
        categories.Add(5, "Потомок выключенной", 4, new[] { 1, 4 });

        products.Add(10, "Активный в Apple", 3, isActive: true);
        products.Add(11, "Выключенный в Apple", 3, isActive: false);
        products.Add(12, "Активный в выключенной", 4, isActive: true);
        products.Add(13, "Активный в потомке выключенной", 5, isActive: true);

        var result = await handler.Handle(new GetShowcaseProductsQuery(1), CancellationToken.None);

        Assert.Equal(1, result.TotalCount);
        Assert.Equal(10, Assert.Single(result.Items).Id);
    }

    [Fact]
    public async Task CategoryWithoutActiveProducts_ReturnsEmptyPage()
    {
        var (handler, categories, _) = Create();
        categories.Add(1, "Электроника", null, null);

        var result = await handler.Handle(new GetShowcaseProductsQuery(1), CancellationToken.None);

        Assert.Equal(0, result.TotalCount);
        Assert.Empty(result.Items);
    }

    [Fact]
    public async Task InactiveCategory_ThrowsNotFound()
    {
        var (handler, categories, _) = Create();
        categories.Add(1, "Выключенная", null, null, isActive: false);

        var ex = await Assert.ThrowsAsync<ScenarioException>(
            () => handler.Handle(new GetShowcaseProductsQuery(1), CancellationToken.None));

        Assert.Equal("Category.NotFound", ex.ErrorCode);
    }

    [Fact]
    public async Task CategoryWithInactiveAncestor_ThrowsNotFound()
    {
        var (handler, categories, _) = Create();
        categories.Add(1, "Выключенный корень", null, null, isActive: false);
        categories.Add(2, "Активный ребёнок", 1, new[] { 1 });

        var ex = await Assert.ThrowsAsync<ScenarioException>(
            () => handler.Handle(new GetShowcaseProductsQuery(2), CancellationToken.None));

        Assert.Equal("Category.NotFound", ex.ErrorCode);
    }

    [Fact]
    public async Task InStock_ReflectsQuantity()
    {
        var (handler, categories, products) = Create();
        categories.Add(1, "Категория", null, null);
        products.Add(10, "В наличии", 1, isActive: true, quantity: 2);
        products.Add(11, "Нет в наличии", 1, isActive: true, quantity: 0);
        products.Add(12, "Количество не задано", 1, isActive: true);

        var result = await handler.Handle(
            new GetShowcaseProductsQuery(1, 1, 20),
            CancellationToken.None);

        Assert.True(result.Items.Single(i => i.Id == 10).InStock);
        Assert.False(result.Items.Single(i => i.Id == 11).InStock);
        Assert.False(result.Items.Single(i => i.Id == 12).InStock);
    }

    [Fact]
    public async Task Pagination_Works()
    {
        var (handler, categories, products) = Create();
        categories.Add(1, "Категория", null, null);

        for (var i = 1; i <= 5; i++)
            products.Add(i, $"Товар {i}", 1, isActive: true);

        var result = await handler.Handle(new GetShowcaseProductsQuery(1, 2, 2), CancellationToken.None);

        Assert.Equal(5, result.TotalCount);
        Assert.Equal(new[] { 3, 4 }, result.Items.Select(i => i.Id));
    }
}

public class GetShowcaseProductByIdHandlerTests
{
    private static (GetShowcaseProductByIdHandler Handler, ShowcaseCategoryRepository Categories, ShowcaseProductRepository Products, ShowcaseAttributeRepository Attributes, ShowcaseTenantService Tenant) Create()
    {
        var categories = new ShowcaseCategoryRepository();
        var products = new ShowcaseProductRepository();
        var attributes = new ShowcaseAttributeRepository();
        var tenant = new ShowcaseTenantService();
        var catalog = new ShowcaseCatalogService(categories, attributes);
        var handler = new GetShowcaseProductByIdHandler(
            products,
            categories,
            attributes,
            new ShowcaseImageUrlBuilder(),
            tenant,
            catalog);
        return (handler, categories, products, attributes, tenant);
    }

    [Fact]
    public async Task HiddenOrInactiveProduct_ThrowsNotFound()
    {
        var (handler, categories, products, _, _) = Create();
        categories.Add(1, "Категория", null, null);
        products.Add(10, "Выключенный", 1, isActive: false);

        var ex = await Assert.ThrowsAsync<ScenarioException>(
            () => handler.Handle(new GetShowcaseProductByIdQuery(10), CancellationToken.None));

        Assert.Equal("Product.NotFound", ex.ErrorCode);
    }

    [Fact]
    public async Task ProductInInactiveCategory_ThrowsNotFound()
    {
        var (handler, categories, products, _, _) = Create();
        categories.Add(1, "Выключенная", null, null, isActive: false);
        products.Add(10, "Активный", 1, isActive: true);

        var ex = await Assert.ThrowsAsync<ScenarioException>(
            () => handler.Handle(new GetShowcaseProductByIdQuery(10), CancellationToken.None));

        Assert.Equal("Product.NotFound", ex.ErrorCode);
    }

    [Fact]
    public async Task VisibleProduct_HasBreadcrumbsAndActiveAttributesOnly()
    {
        var (handler, categories, products, attributes, _) = Create();
        categories.Add(1, "Электроника", null, null);
        categories.Add(2, "Смартфоны", 1, new[] { 1 });
        products.Add(10, "Телефон", 2, isActive: true, quantity: 3, price: 100m);

        var active = CategoryAttribute.Create("Цвет", "Text", null, true);
        var inactive = CategoryAttribute.Create("Скрытый", "Bool", null, false);
        attributes.Items.Add(active);
        attributes.Items.Add(inactive);

        SetId(active, 1);
        SetId(inactive, 2);

        var product = products.Products[10];
        product.SyncAttributeValues(new[]
        {
            new Domain.Products.AttributeValueSyncItem(1, Domain.Attributes.ValueObjects.AttributeValueType.Text, "Чёрный"),
            new Domain.Products.AttributeValueSyncItem(2, Domain.Attributes.ValueObjects.AttributeValueType.Bool, true),
        });

        var result = await handler.Handle(new GetShowcaseProductByIdQuery(10), CancellationToken.None);

        Assert.Equal(new[] { 1, 2 }, result.Breadcrumbs.Select(b => b.Id));
        Assert.Single(result.Attributes);
        Assert.Equal("Цвет", result.Attributes[0].Name);
        Assert.Equal("Чёрный", result.Attributes[0].Value);
        Assert.True(result.InStock);
        Assert.Equal(100m, result.Price);
    }

    [Fact]
    public async Task ShowcaseTenant_HidesPrice()
    {
        var (handler, categories, products, _, tenant) = Create();
        tenant.IsShowcase = true;
        categories.Add(1, "Категория", null, null);
        products.Add(10, "Товар", 1, isActive: true, price: 100m);

        var result = await handler.Handle(new GetShowcaseProductByIdQuery(10), CancellationToken.None);

        Assert.Null(result.Price);
        Assert.Null(result.Currency);
    }

    private static void SetId(object entity, int id)
    {
        var property = entity.GetType().GetProperty("Id")!;
        property.SetValue(entity, id);
    }
}
