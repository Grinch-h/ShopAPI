namespace ShopAPI.Domain.Shared.Exceptions;

[Serializable]
public class ScenarioException : Exception
{
    public string? ErrorCode { get; }

    public ScenarioException() { }

    public ScenarioException(string message) : base(message) { }

    public ScenarioException(string message, string errorCode) : base(message)
    {
        ErrorCode = errorCode;
    }

    public ScenarioException(string message, Exception innerException)
        : base(message, innerException) { }

    public ScenarioException(string message, Exception innerException, string errorCode)
        : base(message, innerException)
    {
        ErrorCode = errorCode;
    }
}