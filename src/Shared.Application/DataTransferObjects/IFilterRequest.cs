namespace Shared.Application.DataTransferObjects;

public interface IFilterRequest
{
    IDictionary<string, string> Filters { get; set; }
}
