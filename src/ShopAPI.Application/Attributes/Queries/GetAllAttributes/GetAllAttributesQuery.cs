using MediatR;
using ShopAPI.Application.Attributes.Queries.GetAttributesList;

namespace ShopAPI.Application.Attributes.Queries.GetAllAttributes;

// Отдаёт все атрибуты без пагинации, по алфавиту — нужно для выпадающих списков
public record GetAllAttributesQuery : IRequest<IReadOnlyList<AttributeListItemDto>>;
