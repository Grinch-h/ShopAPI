using MediatR;

namespace ShopAPI.Application.Categories.Commands.AddCategoryAttribute;

public record AddCategoryAttributeCommand(
    int CategoryId,
    int AttributeId) : IRequest;