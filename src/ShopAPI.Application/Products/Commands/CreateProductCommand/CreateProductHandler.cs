using MediatR;
using ShopAPI.Application.Products.Dtos;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Products.ValueObjects;
using ShopAPI.Domain.Services;

namespace ShopAPI.Application.Products.Commands.CreateProductCommand;

public class CreateProductHandler
    : IRequestHandler<CreateProductCommand, int>
{
    private readonly ProductDomainService _service;
    private readonly IUnitOfWork _uow;

    public CreateProductHandler(
        ProductDomainService service,
        IUnitOfWork uow)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _uow = uow ?? throw new ArgumentNullException(nameof(uow));
    }

    public async Task<int> Handle(
        CreateProductCommand request,
        CancellationToken ct)
    {
        var price = request.Price is not null
            ? new Money(request.Price.Value, request.Price.Currency)
            : null;

        var quantity = request.Quantity.HasValue
            ? new Quantity(request.Quantity.Value)
            : null;

        var attributeValues = request.AttributeValues.ToSyncItems();

        var product = await _uow.ExecuteInSerializableTransactionAsync(async innerCt =>
        {
            var created = await _service.CreateAsync(
                request.Name,
                request.CategoryId,
                price,
                quantity,
                request.MainImageUrl,
                request.AdditionalImageUrls,
                request.Description,
                request.IsActive,
                attributeValues,
                innerCt);

            await _uow.SaveChangesAsync(innerCt);
            return created;
        }, ct);

        return product.Id;
    }
}