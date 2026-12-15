using ShopAPI.Domain.Products.ValueObjects;
using ShopAPI.Domain.Shared.Exceptions;
using ShopAPI.Domain.Tests.Fakes;
using ShopAPI.Domain.Policies;
using Xunit;

namespace ShopAPI.Domain.Tests.Policies;

public class TenantPolicyTests
{
    [Fact]
    public async Task Showcase_WithPrice_Throws()
    {
        var policy = new TenantPolicy(new FakeTenantService { IsShowcase = true });

        var ex = await Assert.ThrowsAsync<DomainException>(
            () => policy.EnsurePriceAllowedAsync(Money.RUB(10m), CancellationToken.None));

        Assert.Equal("Tenant.ShowcaseMustNotHavePrice", ex.ErrorCode);
    }

    [Fact]
    public async Task Showcase_WithoutPrice_IsAllowed()
    {
        var policy = new TenantPolicy(new FakeTenantService { IsShowcase = true });

        await policy.EnsurePriceAllowedAsync(null, CancellationToken.None);
    }

    [Fact]
    public async Task Sale_WithoutPrice_Throws()
    {
        var policy = new TenantPolicy(new FakeTenantService { IsShowcase = false });

        var ex = await Assert.ThrowsAsync<DomainException>(
            () => policy.EnsurePriceAllowedAsync(null, CancellationToken.None));

        Assert.Equal("Tenant.PriceRequired", ex.ErrorCode);
    }

    [Fact]
    public async Task Sale_WithPrice_IsAllowed()
    {
        var policy = new TenantPolicy(new FakeTenantService { IsShowcase = false });

        await policy.EnsurePriceAllowedAsync(Money.RUB(10m), CancellationToken.None);
    }

    [Fact]
    public async Task QuantityTracked_WithoutQuantity_Throws()
    {
        var policy = new TenantPolicy(new FakeTenantService { IsQuantityTracked = true });

        var ex = await Assert.ThrowsAsync<DomainException>(
            () => policy.EnsureQuantityAllowedAsync(null, CancellationToken.None));

        Assert.Equal("Tenant.QuantityRequired", ex.ErrorCode);
    }

    [Fact]
    public async Task QuantityTracked_WithQuantity_IsAllowed()
    {
        var policy = new TenantPolicy(new FakeTenantService { IsQuantityTracked = true });

        await policy.EnsureQuantityAllowedAsync(new Quantity(1), CancellationToken.None);
    }

    [Fact]
    public async Task QuantityNotTracked_WithQuantity_Throws()
    {
        var policy = new TenantPolicy(new FakeTenantService { IsQuantityTracked = false });

        var ex = await Assert.ThrowsAsync<DomainException>(
            () => policy.EnsureQuantityAllowedAsync(new Quantity(1), CancellationToken.None));

        Assert.Equal("Tenant.QuantityNotAllowed", ex.ErrorCode);
    }

    [Fact]
    public async Task QuantityNotTracked_WithoutQuantity_IsAllowed()
    {
        var policy = new TenantPolicy(new FakeTenantService { IsQuantityTracked = false });

        await policy.EnsureQuantityAllowedAsync(null, CancellationToken.None);
    }
}
