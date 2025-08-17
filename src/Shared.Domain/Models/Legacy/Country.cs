using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace Shared.Domain.Models.Legacy;

public class Country
{
    [JsonProperty("countryName")]
    [JsonPropertyName("countryName")]
    public string CountryName { get; set; }

    [JsonProperty("countryCode")]
    [JsonPropertyName("countryCode")]
    public string CountryCode { get; set; }
}
