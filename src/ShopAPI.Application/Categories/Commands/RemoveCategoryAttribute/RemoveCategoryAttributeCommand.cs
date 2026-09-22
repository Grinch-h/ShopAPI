using MediatR;

namespace ShopAPI.Application.Categories.Commands.RemoveCategoryAttribute;

public record RemoveCategoryAttributeCommand(
    int CategoryId,
    int AttributeId) : IRequest;