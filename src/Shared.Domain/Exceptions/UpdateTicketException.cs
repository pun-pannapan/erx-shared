namespace Shared.Domain.Exceptions;

public class UpdateTicketException : ExceptionBase
{
    public UpdateTicketException() : this(null) { }
    public UpdateTicketException(string message) : base(message) { }
}
