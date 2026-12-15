using ShopAPI.Application.Products.Commands.DeleteProduct;
using ShopAPI.Application.Products.Commands.RemoveProductAdditionalImage;
using ShopAPI.Application.Products.Commands.SetProductMainImage;
using ShopAPI.Application.Tests.Fakes;
using ShopAPI.Domain.Products;
using Xunit;

namespace ShopAPI.Application.Tests.Handlers;

public class ProductCommandHandlersTests
{
    [Fact]
    public async Task DeleteProduct_DeletesAllImagesThenRemovesProduct()
    {
        var product = Product.Create(
            "Товар", 1, null, null, "main.png", new[] { "a.png", "b.png" }, null, true);
        var products = new FakeProductRepository { ProductToReturn = product };
        var storage = new FakeImageStorage();
        var unitOfWork = new FakeUnitOfWork();

        var handler = new DeleteProductHandler(products, storage, unitOfWork);
        await handler.Handle(new DeleteProductCommand(1), CancellationToken.None);

        Assert.Equal(new[] { "main.png", "a.png", "b.png" }, storage.DeletedKeys);
        Assert.Same(product, products.RemovedProduct);
        Assert.Equal(1, unitOfWork.SaveCount);
    }

    [Fact]
    public async Task SetMainImage_ReplacesImage_ChecksRowVersion_AndDeletesOldFile()
    {
        var product = Product.Create(
            "Товар", 1, null, null, "old.png", null, null, true);
        var products = new FakeProductRepository { ProductToReturn = product };
        var storage = new FakeImageStorage();
        var unitOfWork = new FakeUnitOfWork();

        var handler = new SetProductMainImageHandler(products, storage, unitOfWork);
        await handler.Handle(new SetProductMainImageCommand(1, "new.png", 55), CancellationToken.None);

        Assert.Equal("new.png", product.MainImage!.Value);
        Assert.Equal(new[] { "old.png" }, storage.DeletedKeys);
        Assert.Same(product, unitOfWork.LastEntity);
        Assert.Equal(55u, unitOfWork.LastRowVersion);
        Assert.Equal(1, unitOfWork.SaveCount);
    }

    [Fact]
    public async Task SetMainImage_Null_RemovesImageAndDeletesFile()
    {
        var product = Product.Create(
            "Товар", 1, null, null, "old.png", null, null, true);
        var products = new FakeProductRepository { ProductToReturn = product };
        var storage = new FakeImageStorage();
        var unitOfWork = new FakeUnitOfWork();

        var handler = new SetProductMainImageHandler(products, storage, unitOfWork);
        await handler.Handle(new SetProductMainImageCommand(1, null, 56), CancellationToken.None);

        Assert.Null(product.MainImage);
        Assert.Equal(new[] { "old.png" }, storage.DeletedKeys);
        Assert.Equal(56u, unitOfWork.LastRowVersion);
    }

    [Fact]
    public async Task RemoveAdditionalImage_ChecksRowVersion_AndDeletesFile()
    {
        var product = Product.Create(
            "Товар", 1, null, null, null, new[] { "a.png" }, null, true);
        var products = new FakeProductRepository { ProductToReturn = product };
        var storage = new FakeImageStorage();
        var unitOfWork = new FakeUnitOfWork();

        var handler = new RemoveProductAdditionalImageHandler(products, storage, unitOfWork);
        await handler.Handle(new RemoveProductAdditionalImageCommand(1, 0, 77), CancellationToken.None);

        Assert.Empty(product.AdditionalImages);
        Assert.Equal(new[] { "a.png" }, storage.DeletedKeys);
        Assert.Equal(77u, unitOfWork.LastRowVersion);
        Assert.Equal(1, unitOfWork.SaveCount);
    }
}
