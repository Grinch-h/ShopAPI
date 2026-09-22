using MediatR;

namespace ShopAPI.Application.Attributes.Commands.DeleteCategoryAttribute;

public record DeleteCategoryAttributeCommand(int AttributeId) : IRequest;