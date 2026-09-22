namespace ShopAPI.Domain.Shared;

public record PagedResult<T>(IReadOnlyList<T> Items, int TotalCount);