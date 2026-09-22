using MediatR;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Shared.Exceptions;

namespace ShopAPI.Application.Products.Commands.ToggleProductActive;

public class ToggleProductActiveHandler
    : IRequestHandler<ToggleProductActiveCommand>
{
    private readonly IProductRepository _products;
    private readonly IUnitOfWork _uow;

    public ToggleProductActiveHandler(
        IProductRepository products,
        IUnitOfWork uow)
    {
        _products = products ?? throw new ArgumentNullException(nameof(products));
        _uow = uow ?? throw new ArgumentNullException(nameof(uow));
    }

    public async Task Handle(
        ToggleProductActiveCommand request,
        CancellationToken ct)
    {
        var product = await _products.GetByIdAsync(request.ProductId, ct)
            ?? throw new ScenarioException(
                $"Продукт с id {request.ProductId} не найден",
                "Product.NotFound");

        product.Toggle();
        await _uow.SaveChangesAsync(ct);
    }
}