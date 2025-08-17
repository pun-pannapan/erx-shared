using Shared.Domain.DataTransferObjects.AlphaPoint.Enums;

namespace Shared.Domain.Models.MySql;

public class ApexTrade
{
    public int TradeId { get; set; }
    public int AccountId { get; set; }
    public int CounterPartyAccountId { get; set; }
    public int InstrumentId { get; set; }
    public decimal Quantity { get; set; }
    public decimal Value { get; set; }
    public Side Side { get; set; }
    public DateTime TradeDateTime { get; set; }
}
