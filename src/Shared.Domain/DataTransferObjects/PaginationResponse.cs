namespace Shared.Domain.DataTransferObjects;

public class PaginationResponse<T>
{
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
    public IEnumerable<T> Data { get; set; }
}
