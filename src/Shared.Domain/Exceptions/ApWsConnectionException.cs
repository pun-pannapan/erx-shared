namespace Shared.Domain.Exceptions;

public class ApWsConnectionException : ExceptionBase
{
    public ApWsConnectionException() : this(null) { }
    public ApWsConnectionException(string message) : base(message) { }
}
