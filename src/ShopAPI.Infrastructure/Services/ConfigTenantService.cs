using Microsoft.Extensions.Options;
using ShopAPI.Domain.Interfaces.Services;
using ShopAPI.Infrastructure.Options;

namespace ShopAPI.Infrastructure.Services;

public class ConfigTenantService : ITenantService
{
    private readonly TenantOptions _options;

    public ConfigTenantService(IOptions<TenantOptions> options)
    {
        _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
    }

    public Task<int> GetCurrentTenantIdAsync(CancellationToken cancellationToken)
    {
        return Task.FromResult(_options.CurrentTenantId);
    }

    public Task<bool> IsShowcaseAsync(CancellationToken cancellationToken)
    {
        return Task.FromResult(_options.IsShowcase);
    }

    public Task<bool> IsQuantityTrackedAsync(CancellationToken cancellationToken)
    {
        return Task.FromResult(_options.IsQuantityTracked);
    }
}