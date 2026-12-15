using ShopAPI.Application.Showcase.Queries.GetActiveCatalog;
using Xunit;

namespace ShopAPI.Application.Tests.Showcase;

public class GetActiveCatalogHandlerTests
{
    private static (GetActiveCatalogHandler Handler, ShowcaseCategoryRepository Repo) Create()
    {
        var repo = new ShowcaseCategoryRepository();
        return (new GetActiveCatalogHandler(repo, new ShowcaseImageUrlBuilder()), repo);
    }

    [Fact]
    public async Task InactiveCategoryAndItsSubtree_AreExcluded()
    {
        var (handler, repo) = Create();
        repo.Add(1, "Электроника", null, null);
        repo.Add(2, "Смартфоны", 1, new[] { 1 });
        repo.Add(3, "Выключенная", 1, new[] { 1 }, isActive: false);
        repo.Add(4, "Потомок выключенной", 3, new[] { 1, 3 });

        var tree = await handler.Handle(new GetActiveCatalogQuery(), CancellationToken.None);

        Assert.Single(tree);
        Assert.Equal(1, tree[0].Id);
        Assert.Single(tree[0].Children);
        Assert.Equal(2, tree[0].Children[0].Id);
    }

    [Fact]
    public async Task ActiveChildOfInactiveParent_IsExcluded()
    {
        var (handler, repo) = Create();
        repo.Add(1, "Корень", null, null, isActive: false);
        repo.Add(2, "Ребёнок", 1, new[] { 1 });

        var tree = await handler.Handle(new GetActiveCatalogQuery(), CancellationToken.None);

        Assert.Empty(tree);
    }

    [Fact]
    public async Task EmptyRepository_ReturnsEmpty()
    {
        var (handler, _) = Create();

        var tree = await handler.Handle(new GetActiveCatalogQuery(), CancellationToken.None);

        Assert.Empty(tree);
    }

    [Fact]
    public async Task LeafMarkedOnlyForCategoriesWithoutVisibleChildren()
    {
        var (handler, repo) = Create();
        repo.Add(1, "Корень", null, null);
        repo.Add(2, "Лист", 1, new[] { 1 });
        repo.Add(3, "Скрытый лист", 1, new[] { 1 }, isActive: false);

        var tree = await handler.Handle(new GetActiveCatalogQuery(), CancellationToken.None);

        Assert.False(tree[0].IsLeaf);
        Assert.True(tree[0].Children[0].IsLeaf);
    }
}
