using ShopAPI.Domain.Shared.Exceptions;

namespace ShopAPI.Domain.Shared.ValueObjects;

public abstract class IntValueObject<T> : IEquatable<T>
    where T : IntValueObject<T>
{
    private readonly int _value;
    public int Value => _value;

    protected IntValueObject(int value)
    {
        var error = Validate(value);
        if (error is not null)
            throw error;

        _value = value;
    }

    protected abstract DomainException? Validate(int value);

    public bool Equals(T? other)
    {
        if (other is null)
            return false;
        return Value == other.Value;
    }

    public override bool Equals(object? obj) => Equals(obj as T);

    public override int GetHashCode() => Value.GetHashCode();

    public static bool operator ==(IntValueObject<T>? first, IntValueObject<T>? second)
        => Equals(first, second);

    public static bool operator !=(IntValueObject<T>? first, IntValueObject<T>? second)
        => !Equals(first, second);
}