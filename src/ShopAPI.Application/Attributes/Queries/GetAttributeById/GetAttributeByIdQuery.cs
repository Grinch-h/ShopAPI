using MediatR;

namespace ShopAPI.Application.Attributes.Queries.GetAttributeById;

public record GetAttributeByIdQuery(int AttributeId) : IRequest<AttributeDetailDto>;