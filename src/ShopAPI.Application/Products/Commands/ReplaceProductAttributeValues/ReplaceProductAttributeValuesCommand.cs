using MediatR;
using ShopAPI.Application.Products.Dtos;

namespace ShopAPI.Application.Products.Commands.ReplaceProductAttributeValues;

public record ReplaceProductAttributeValuesCommand(
    int ProductId,
    IReadOnlyList<AttributeValueInputDto> AttributeValues,
    uint RowVersion) : IRequest;