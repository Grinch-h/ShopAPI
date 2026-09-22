namespace ShopAPI.Domain.Shared.Exceptions;

[Serializable]
public class TechnicalException : Exception
{
    public string? ErrorCode { get; }

    public TechnicalException() { }

    public TechnicalException(string message) : base(message) { }

    public TechnicalException(string message, string errorCode) : base(message)
    {
        ErrorCode = errorCode;
    }

    public TechnicalException(string message, Exception innerException)
        : base(message, innerException) { }

    public TechnicalException(string message, Exception innerException, string errorCode)
        : base(message, innerException)
    {
        ErrorCode = errorCode;
    }
}