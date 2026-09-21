using ShopAPI.Domain.Shared.Exceptions;

namespace ShopAPI.Domain.Products.ValueObjects;

public class Money : IEquatable<Money>
{
    private static readonly HashSet<string> AllowedCurrencies = new()
    {
        "RUB", "KZT", "BYN", "USD", "EUR"
    };

    public decimal Value { get; }
    public string Currency { get; }

    public Money(decimal value, string currency)
    {
        if (string.IsNullOrWhiteSpace(currency))
            throw new DomainException("Название валюты не может быть пустым", "Money.CurrencyEmpty");

        var upper = currency.ToUpperInvariant();

        if (!AllowedCurrencies.Contains(upper))
            throw new DomainException(
                $"Данная валюта '{currency}' не поддерживается. Список поддерживаемых валют: {string.Join(", ", AllowedCurrencies)}",
                "Money.CurrencyNotSupported");

        if (value <= 0)
            throw new DomainException("Сумма денег должна быть положительной", "Money.NonPositiveAmount");

        Value = value;
        Currency = upper;
    }

    public static Money RUB(decimal value) => new(value, "RUB");
    public static Money KZT(decimal value) => new(value, "KZT");
    public static Money BYN(decimal value) => new(value, "BYN");
    public static Money USD(decimal value) => new(value, "USD");
    public static Money EUR(decimal value) => new(value, "EUR");

    public Money Add(Money other)
    {
        if (other is null) throw new ArgumentNullException(nameof(other));

        if (other.Currency != Currency)
            throw new DomainException(
                $"Нельзя сложить {Currency} и {other.Currency}",
                "Money.CurrencyMismatch");

        return new Money(Value + other.Value, Currency);
    }

    public Money Multiply(decimal multiplier)
    {
        if (multiplier < 0)
            throw new DomainException("Множитель не может быть отрицательным", "Money.NegativeMultiplier");

        return new Money(Value * multiplier, Currency);
    }

    public bool Equals(Money? other)
    {
        if (other is null) return false;
        return Currency == other.Currency && Value == other.Value;
    }

    public override bool Equals(object? obj) => Equals(obj as Money);
    public override int GetHashCode() => HashCode.Combine(Value, Currency);

    public static bool operator ==(Money? left, Money? right) => Equals(left, right);
    public static bool operator !=(Money? left, Money? right) => !Equals(left, right);
}