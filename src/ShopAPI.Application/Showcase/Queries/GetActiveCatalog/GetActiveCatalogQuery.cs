using MediatR;

namespace ShopAPI.Application.Showcase.Queries.GetActiveCatalog;

public record GetActiveCatalogQuery : IRequest<IReadOnlyList<ShowcaseCategoryNodeDto>>;
