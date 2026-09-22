using MediatR;

namespace ShopAPI.Application.Attributes.Commands.CreateCategoryAttribute;

public record CreateCategoryAttributeCommand(
    string Name,
    string ValueTypeCode,
    string? Unit) : IRequest<int>;