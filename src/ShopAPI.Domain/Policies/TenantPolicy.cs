using ShopAPI.Domain.Interfaces.Services;
using ShopAPI.Domain.Products.ValueObjects;
using ShopAPI.Domain.Shared.Exceptions;

namespace ShopAPI.Domain.Policies;

public class TenantPolicy
{
    private readonly ITenantService _tenantService;

    public TenantPolicy(ITenantService tenantService)
    {
        _tenantService = tenantService ?? throw new ArgumentNullException(nameof(tenantService));
    }

    public async Task EnsurePriceAllowedAsync(Money? price, CancellationToken ct)
    {
        var isShowcase = await _tenantService.IsShowcaseAsync(ct);

        if (isShowcase && price is not null)
            throw new DomainException(
                "В режиме витрины цена не должна быть указана",
                "Tenant.ShowcaseMustNotHavePrice");

        if (!isShowcase && price is null)
            throw new DomainException(
                "В режиме продажи цена обязательна",
                "Tenant.PriceRequired");
    }

    public async Task EnsureQuantityAllowedAsync(Quantity? quantity, CancellationToken ct)
    {
        var tracked = await _tenantService.IsQuantityTrackedAsync(ct);

        if (tracked && quantity is null)
            throw new DomainException(
                "Магазин отслеживает количество: количество обязательно",
                "Tenant.QuantityRequired");

        if (!tracked && quantity is not null)
            throw new DomainException(
                "Магазин не отслеживает количество: количество не должно быть указано",
                "Tenant.QuantityNotAllowed");
    }
}