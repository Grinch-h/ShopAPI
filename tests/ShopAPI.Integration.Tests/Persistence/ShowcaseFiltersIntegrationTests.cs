using ShopAPI.Application.Abstractions;
using ShopAPI.Application.Products.Queries.GetCatalogProducts;
using ShopAPI.Application.Showcase.Filters;
using ShopAPI.Application.Showcase.Queries.GetCategoryFilters;
using ShopAPI.Application.Showcase.Queries.GetShowcaseProducts;
using ShopAPI.Application.Showcase.Services;
using ShopAPI.Domain.Attributes;
using ShopAPI.Domain.Categories;
using ShopAPI.Domain.Products;
using ShopAPI.Domain.Products.ValueObjects;
using ShopAPI.Domain.Interfaces.Services;
using ShopAPI.Domain.Shared.Exceptions;
using ShopAPI.Infrastructure.Repositories;
using Xunit;

namespace ShopAPI.Integration.Tests.Persistence;

public class ShowcaseFiltersIntegrationTests : IClassFixture<PostgresFixture>
{
    private readonly PostgresFixture _fixture;

    public ShowcaseFiltersIntegrationTests(PostgresFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task EfFiltersSortDescriptorsAndAdminMode_WorkAgainstRealPostgres()
    {
        var ct = TestContext.Current.CancellationToken;

        var text = CategoryAttribute.Create("Цвет", "Text", null, true);
        var number = CategoryAttribute.Create("Память", "Decimal", "ГБ", true);
        var flag = CategoryAttribute.Create("Зарядка", "Bool", null, true);

        await using var context = _fixture.CreateContext();
        context.CategoryAttributes.AddRange(text, number, flag);
        await context.SaveChangesAsync(ct);

        var root = Category.Create("Электроника", null, true, null, Array.Empty<int>(),
            new[] { text.Id, number.Id, flag.Id });
        context.Categories.Add(root);
        await context.SaveChangesAsync(ct);

        var child = Category.Create("Смартфоны", null, true, root.Id, new[] { root.Id }, null);
        context.Categories.Add(child);
        await context.SaveChangesAsync(ct);

        async Task<Product> AddProductAsync(
            string name,
            string? color,
            decimal? memory,
            bool? charging,
            bool isActive)
        {
            var product = Product.Create(name, child.Id, new Money(1000m, "RUB"), new Quantity(1),
                null, null, null, isActive);

            product.SyncAttributeValues(new[]
            {
                new AttributeValueSyncItem(text.Id, text.ValueType, color),
                new AttributeValueSyncItem(number.Id, number.ValueType, memory),
                new AttributeValueSyncItem(flag.Id, flag.ValueType, charging),
            });

            context.Products.Add(product);
            await context.SaveChangesAsync(ct);
            return product;
        }

        var p1 = await AddProductAsync("A", "Чёрный", 128m, true, true);
        var p2 = await AddProductAsync("B", "Чёрный", 256m, false, true);
        var p3 = await AddProductAsync("C", "Титан", 512m, true, true);
        var p4 = await AddProductAsync("D", "Чёрный", 256m, false, false);
        var p5 = await AddProductAsync("E", "Синий", null, true, true);

        var repository = new ProductAttributeFilterRepository(context);
        var categoryIds = new[] { child.Id };

        var byText = await repository.FilterProductIdsAsync(
            categoryIds,
            new[] { new AttributeFilter(text.Id, AttributeFilterKind.Text, "Чёрный", null, null, null) },
            null, 1, 20, includeInactive: false, ct);
        Assert.Equal(new[] { p1.Id, p2.Id }, byText.ProductIds);

        var withInactive = await repository.FilterProductIdsAsync(
            categoryIds,
            new[] { new AttributeFilter(text.Id, AttributeFilterKind.Text, "Чёрный", null, null, null) },
            null, 1, 20, includeInactive: true, ct);
        Assert.Equal(new[] { p1.Id, p2.Id, p4.Id }, withInactive.ProductIds);

        var decimalRange = await repository.FilterProductIdsAsync(
            categoryIds,
            new[] { new AttributeFilter(number.Id, AttributeFilterKind.Decimal, null, 200m, 512m, null) },
            null, 1, 20, false, ct);
        Assert.Equal(new[] { p2.Id, p3.Id }, decimalRange.ProductIds);

        var onlyMin = await repository.FilterProductIdsAsync(
            categoryIds,
            new[] { new AttributeFilter(number.Id, AttributeFilterKind.Decimal, null, 512m, null, null) },
            null, 1, 20, false, ct);
        Assert.Equal(new[] { p3.Id }, onlyMin.ProductIds);

        var onlyMax = await repository.FilterProductIdsAsync(
            categoryIds,
            new[] { new AttributeFilter(number.Id, AttributeFilterKind.Decimal, null, null, 128m, null) },
            null, 1, 20, false, ct);
        Assert.Equal(new[] { p1.Id }, onlyMax.ProductIds);

        var boolFalse = await repository.FilterProductIdsAsync(
            categoryIds,
            new[] { new AttributeFilter(flag.Id, AttributeFilterKind.Bool, null, null, null, false) },
            null, 1, 20, false, ct);
        Assert.Equal(new[] { p2.Id }, boolFalse.ProductIds);

        var sortedAsc = await repository.FilterProductIdsAsync(
            categoryIds, Array.Empty<AttributeFilter>(), new AttributeSort(number.Id, false),
            1, 20, false, ct);
        Assert.Equal(new[] { p1.Id, p2.Id, p3.Id, p5.Id }, sortedAsc.ProductIds);

        var sortedDesc = await repository.FilterProductIdsAsync(
            categoryIds, Array.Empty<AttributeFilter>(), new AttributeSort(number.Id, true),
            1, 20, false, ct);
        Assert.Equal(new[] { p3.Id, p2.Id, p1.Id, p5.Id }, sortedDesc.ProductIds);

        var page = await repository.FilterProductIdsAsync(
            categoryIds, Array.Empty<AttributeFilter>(), null, 2, 2, false, ct);
        Assert.Equal(new[] { p3.Id, p5.Id }, page.ProductIds);
        Assert.Equal(4, page.TotalCount);

        var descriptors = await repository.GetFilterDescriptorsAsync(
            categoryIds, new[] { text.Id, number.Id, flag.Id }, includeInactive: false, ct);

        var textDescriptor = descriptors.Single(d => d.AttributeId == text.Id);
        Assert.Equal(new[] { "Синий", "Титан", "Чёрный" }, textDescriptor.TextOptions.Select(o => o.Value));
        Assert.Equal(new[] { 1, 1, 2 }, textDescriptor.TextOptions.Select(o => o.Count));

        var numberDescriptor = descriptors.Single(d => d.AttributeId == number.Id);
        Assert.Equal(128m, numberDescriptor.Min);
        Assert.Equal(512m, numberDescriptor.Max);

        var boolDescriptor = descriptors.Single(d => d.AttributeId == flag.Id);
        Assert.True(boolDescriptor.HasTrue);
        Assert.True(boolDescriptor.HasFalse);

        // Проверяем сценарий витрины с реальными репозиториями: валидация фильтра
        // по унаследованному атрибуту и выдача активных товаров.
        var categories = new CategoryRepository(context);
        var attributes = new CategoryAttributeRepository(context);
        var products = new ProductRepository(context);
        var catalog = new ShowcaseCatalogService(categories, attributes);
        var handler = new GetShowcaseProductsHandler(
            products,
            repository,
            new StubImageUrlBuilder(),
            new StubTenantService(),
            catalog);

        var showcase = await handler.Handle(
            new GetShowcaseProductsQuery(
                child.Id,
                Filters: new[] { new AttributeFilter(text.Id, AttributeFilterKind.Text, "Чёрный", null, null, null) }),
            ct);

        Assert.Equal(new[] { p1.Id, p2.Id }, showcase.Items.Select(i => i.Id));
        Assert.Equal(2, showcase.TotalCount);

        var filtersHandler = new GetCategoryFiltersHandler(repository, catalog);
        var filterDescriptors = await filtersHandler.Handle(new GetCategoryFiltersQuery(child.Id), ct);
        Assert.Equal(3, filterDescriptors.Count);

        // В админском режиме неактивный товар участвует и в фильтрах, и в выдаче.
        var adminDescriptors = await filtersHandler.Handle(new GetCategoryFiltersQuery(child.Id, IncludeInactive: true), ct);
        var adminText = adminDescriptors.Single(d => d.AttributeId == text.Id);
        Assert.Equal(3, adminText.TextOptions.Single(o => o.Value == "Чёрный").Count);

        var adminHandler = new GetCatalogProductsHandler(products, repository, new StubImageUrlBuilder(), catalog);
        var adminAll = await adminHandler.Handle(new GetCatalogProductsQuery(child.Id, 1, 20), ct);
        Assert.Equal(5, adminAll.TotalCount);
        Assert.Contains(adminAll.Items, i => i.Id == p4.Id && !i.IsActive);

        var adminFiltered = await adminHandler.Handle(
            new GetCatalogProductsQuery(
                child.Id,
                1,
                20,
                new[] { new AttributeFilter(text.Id, AttributeFilterKind.Text, "Чёрный", null, null, null) }),
            ct);
        Assert.Equal(new[] { p1.Id, p2.Id, p4.Id }, adminFiltered.Items.Select(i => i.Id));

        // Валидация: тип фильтра и сортировка должны соответствовать атрибуту.
        var typeMismatch = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new GetShowcaseProductsQuery(
                child.Id,
                1,
                20,
                new[] { new AttributeFilter(text.Id, AttributeFilterKind.Decimal, null, 1m, null, null) }),
            ct));
        Assert.Equal("Filter.TypeMismatch", typeMismatch.ErrorCode);

        var sortMismatch = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new GetShowcaseProductsQuery(child.Id, 1, 20, null, new AttributeSort(text.Id, false)),
            ct));
        Assert.Equal("Filter.SortNotNumeric", sortMismatch.ErrorCode);

        // Неактивная категория открывается в админском каталоге, но скрыта на витрине.
        var hiddenCategory = Category.Create(
            "Скрытая", null, false, root.Id, new[] { root.Id }, null);
        context.Categories.Add(hiddenCategory);
        await context.SaveChangesAsync(ct);

        var hiddenProduct = Product.Create(
            "Скрытый товар", hiddenCategory.Id, new Money(100m, "RUB"), new Quantity(1),
            null, null, null, true);
        hiddenProduct.SyncAttributeValues(new[]
        {
            new AttributeValueSyncItem(text.Id, text.ValueType, "Серый"),
            new AttributeValueSyncItem(number.Id, number.ValueType, 64m),
            new AttributeValueSyncItem(flag.Id, flag.ValueType, false),
        });
        context.Products.Add(hiddenProduct);
        await context.SaveChangesAsync(ct);

        var adminHidden = await adminHandler.Handle(new GetCatalogProductsQuery(hiddenCategory.Id, 1, 20), ct);
        Assert.Equal(hiddenProduct.Id, Assert.Single(adminHidden.Items).Id);

        await Assert.ThrowsAsync<ScenarioException>(() => handler.Handle(
            new GetShowcaseProductsQuery(hiddenCategory.Id), ct));
    }

    private sealed class StubImageUrlBuilder : IImageUrlBuilder
    {
        public string BuildUrl(string key) => key;
        public string ToKey(string url) => url;
    }

    private sealed class StubTenantService : ITenantService
    {
        public Task<int> GetCurrentTenantIdAsync(CancellationToken ct) => Task.FromResult(1);
        public Task<bool> IsShowcaseAsync(CancellationToken ct) => Task.FromResult(false);
        public Task<bool> IsQuantityTrackedAsync(CancellationToken ct) => Task.FromResult(true);
    }
}
