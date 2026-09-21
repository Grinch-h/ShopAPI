namespace ShopAPI.Domain.Interfaces.Services;

public interface ITenantService
{
    Task<int> GetCurrentTenantIdAsync(CancellationToken ct);
    Task<bool> IsShowcaseAsync(CancellationToken ct);
    Task<bool> IsQuantityTrackedAsync(CancellationToken ct);
}