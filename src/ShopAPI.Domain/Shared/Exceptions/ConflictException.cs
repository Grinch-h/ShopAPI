namespace ShopAPI.Domain.Shared.Exceptions;

[Serializable]
public class ConflictException : Exception
{
    public string? ErrorCode { get; }

    public ConflictException() { }

    public ConflictException(string message) : base(message) { }

    public ConflictException(string message, string errorCode) : base(message)
    {
        ErrorCode = errorCode;
    }

    public ConflictException(string message, Exception innerException) : base(message, innerException) { }

    public ConflictException(string message, Exception innerException, string errorCode)
        : base(message, innerException)
    {
        ErrorCode = errorCode;
    }
}