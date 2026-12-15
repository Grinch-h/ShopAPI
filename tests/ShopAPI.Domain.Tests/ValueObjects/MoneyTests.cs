using ShopAPI.Domain.Products.ValueObjects;
using ShopAPI.Domain.Shared.Exceptions;
using Xunit;

namespace ShopAPI.Domain.Tests.ValueObjects;

public class MoneyTests
{
    [Fact]
    public void Constructor_NormalizesCurrencyToUpper()
    {
        var money = new Money(100m, "rub");

        Assert.Equal(100m, money.Value);
        Assert.Equal("RUB", money.Currency);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_RejectsNonPositiveAmount(decimal value)
    {
        var ex = Assert.Throws<DomainException>(() => new Money(value, "RUB"));

        Assert.Equal("Money.NonPositiveAmount", ex.ErrorCode);
    }

    [Fact]
    public void Constructor_RejectsUnsupportedCurrency()
    {
        var ex = Assert.Throws<DomainException>(() => new Money(1m, "GBP"));

        Assert.Equal("Money.CurrencyNotSupported", ex.ErrorCode);
    }

    [Fact]
    public void Constructor_RejectsEmptyCurrency()
    {
        var ex = Assert.Throws<DomainException>(() => new Money(1m, "  "));

        Assert.Equal("Money.CurrencyEmpty", ex.ErrorCode);
    }

    [Fact]
    public void Add_SameCurrency_ReturnsSum()
    {
        var sum = Money.RUB(10m).Add(Money.RUB(5m));

        Assert.Equal(Money.RUB(15m), sum);
    }

    [Fact]
    public void Add_DifferentCurrencies_Throws()
    {
        var ex = Assert.Throws<DomainException>(() => Money.RUB(10m).Add(Money.USD(5m)));

        Assert.Equal("Money.CurrencyMismatch", ex.ErrorCode);
    }

    [Fact]
    public void Multiply_PositiveMultiplier_ReturnsProduct()
    {
        Assert.Equal(Money.RUB(30m), Money.RUB(10m).Multiply(3m));
    }

    [Fact]
    public void Multiply_NegativeMultiplier_Throws()
    {
        var ex = Assert.Throws<DomainException>(() => Money.RUB(10m).Multiply(-1m));

        Assert.Equal("Money.NegativeMultiplier", ex.ErrorCode);
    }

    [Fact]
    public void Equality_ComparesValueAndCurrency()
    {
        Assert.Equal(Money.RUB(10m), new Money(10m, "rub"));
        Assert.NotEqual(Money.RUB(10m), Money.USD(10m));
    }
}
