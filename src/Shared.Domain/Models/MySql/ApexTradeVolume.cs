using Shared.Domain.DataTransferObjects.AlphaPoint.Enums;

namespace Shared.Domain.Models.MySql;

public class ApexTradeVolume
{
    public int InstrumentId { get; set; }
    public string InstrumentSymbol { get; set; }
    public int Product1Id { get; set; }
    public string Product1Symbol { get; set; }
    public int Product2Id { get; set; }
    public string Product2Symbol { get; set; }
    public Side Side { get; set; }
    public decimal Total { get; set; }
}
