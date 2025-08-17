using System.Text.Json.Serialization;

namespace Shared.Domain.Models.MasterData;

public class TitleMasterData : MasterData
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public TitleType TitleType { get; set; }
    public string Flag { get; set; }
    public string AbbreviationThai { get; set; }
    public string AbbreviationEnglish { get; set; }
    public string DescriptionThai { get; set; }
    public string DescriptionEnglish { get; set; }
}
