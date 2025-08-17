using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace Shared.Domain.Models.Legacy;

public class AddressVerification
{
    [JsonPropertyName("reasonOfDuplication")]
    [JsonProperty("reasonOfDuplication")]
    public string ReasonOfDuplication { get; set; }

    [JsonPropertyName("verifyDateTimeUtc")]
    [JsonProperty("verifyDateTimeUtc")]
    public long VerifyDateTimeUtc { get; set; }
}
