using MediatR;
using ShopAPI.Application.Attributes.Queries.GetAttributesList;

namespace ShopAPI.Application.Attributes.Queries.GetAllAttributes;

/// <summary>Все атрибуты без пагинации (для выпадающих списков), отсортированы по имени.</summary>
public record GetAllAttributesQuery : IRequest<IReadOnlyList<AttributeListItemDto>>;
