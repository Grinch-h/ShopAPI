using MediatR;

namespace ShopAPI.Application.Attributes.Commands.ToggleCategoryAttribute;

public record ToggleCategoryAttributeCommand(int AttributeId) : IRequest;