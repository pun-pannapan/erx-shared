namespace Shared.Domain.Exceptions;

public class CreateTicketException : ExceptionBase
{
    public CreateTicketException() : this("Create ticket failed") { }
    public CreateTicketException(string message) : base(message) { }
}
