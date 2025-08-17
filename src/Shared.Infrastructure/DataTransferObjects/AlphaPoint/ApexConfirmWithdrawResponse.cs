using System.Text.Json.Serialization;

namespace Shared.Infrastructure.DataTransferObjects.AlphaPoint;

internal class ApexConfirmWithdrawResponse
{
    public bool Result { get; set; }
    [JsonPropertyName("errormsg")]
    public string ErrorMessage { get; set; }
}
