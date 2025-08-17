using Shared.Domain.Attributes;

namespace Shared.Domain.Models;

[DatabaseName("sec")]
[ContainerName("dailyexchangerate")]
public class DailyExchangeRate : IBaseModel
{
    public string Symbol1 { get; set; }
    public string Symbol2 { get; set; }
    public decimal Rate { get; set; }
    public decimal? MarketCap { get; set; }
    public bool IsFromInternal { get; set; }
    [PartitionKey]
    public string ThaiDate { get; set; }
    public DateTime CreatedDateTime { get; set; }
    public string Id { get; set; }
    public DateTime CreateDateTime { get; set; }
}
