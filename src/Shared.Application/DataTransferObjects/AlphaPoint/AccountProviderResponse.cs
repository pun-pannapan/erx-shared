using System.Text.Json.Serialization;

namespace Shared.Application.DataTransferObjects.AlphaPoint;

public class AccountProviderResponse
{
    [JsonPropertyName("result")]
    public bool Result { get; set; }
    [JsonPropertyName("errormsg")]
    public object ErrorMessage { get; set; }
    [JsonPropertyName("statuscode")]
    public int StatusCode { get; set; }
    public List<AccountProviderInfo> AccountProviderInfos { get; set; }
}
