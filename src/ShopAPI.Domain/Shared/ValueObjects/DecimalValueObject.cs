using ShopAPI.Domain.Shared.Exceptions;

namespace ShopAPI.Domain.Shared.ValueObjects;

public abstract class DecimalValueObject<T> : IEquatable<T>
    where T : DecimalValueObject<T>
{
    private readonly decimal _value;
    public decimal Value => _value;

    protected DecimalValueObject(decimal value)
    {
        var error = Validate(value);
        if (error is not null)
            throw error;

        _value = value;
    }

    protected abstract DomainException? Validate(decimal value);

    public bool Equals(T? other)
    {
        if (other is null)
            return false;
        return Value == other.Value;
    }

    public override bool Equals(object? obj) => Equals(obj as T);

    public override int GetHashCode() => Value.GetHashCode();

    public static bool operator ==(DecimalValueObject<T>? first, DecimalValueObject<T>? second)
        => Equals(first, second);

    public static bool operator !=(DecimalValueObject<T>? first, DecimalValueObject<T>? second)
        => !Equals(first, second);
}