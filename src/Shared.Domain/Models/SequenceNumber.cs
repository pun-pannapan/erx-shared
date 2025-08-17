using Shared.Domain.Attributes;
using Shared.Domain.Enums;
using System.Text.Json.Serialization;

namespace Shared.Domain.Models;

[DatabaseName("exchange")]
[ContainerName("sequence-number")]
public class SequenceNumber : IBaseModel
{
    public string Id { get; set; }
    [PartitionKey]
    [JsonConverter(typeof(JsonStringEnumConverter))]
    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public SequenceNumberType Type { get; set; }
    public int Sequence { get; set; }
    public DateTime CreatedDateTime { get; set; }
    public DateTime LastModifiedDateTime { get; set; }
}
