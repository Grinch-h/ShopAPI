using ShopAPI.Domain.Shared.Exceptions;

namespace ShopAPI.Domain.Shared.ValueObjects;

public abstract class StringValueObject<T> : IEquatable<T>
    where T : StringValueObject<T>
{
    private readonly string _value;
    public string Value => _value;

    protected StringValueObject(string value)
    {
        if (value is null)
            throw new ArgumentNullException(nameof(value));

        var trimmed = value.Trim();

        var error = Validate(trimmed);
        if (error is not null)
            throw error;

        _value = trimmed;
    }

    protected abstract DomainException? Validate(string value);

    public bool Equals(T? other)
    {
        if (other is null)
            return false;
        return Value == other.Value;
    }

    public override bool Equals(object? obj) => Equals(obj as T);

    public override int GetHashCode() => Value.GetHashCode();

    public static bool operator ==(StringValueObject<T>? first, StringValueObject<T>? second)
        => Equals(first, second);

    public static bool operator !=(StringValueObject<T>? first, StringValueObject<T>? second)
        => !Equals(first, second);
}