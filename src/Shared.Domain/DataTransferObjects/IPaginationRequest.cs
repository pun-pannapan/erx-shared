using System.Text.Json.Serialization;

namespace Shared.Domain.DataTransferObjects;

public interface IPaginationRequest
{
    [JsonIgnore]
    int Page { get; set; }
    [JsonIgnore]
    int PageSize { get; set; }
}
