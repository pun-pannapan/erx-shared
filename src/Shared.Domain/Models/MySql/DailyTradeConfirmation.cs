using Shared.Domain.DataTransferObjects.AlphaPoint.Enums;

namespace Shared.Domain.Models.MySql;

public class DailyTradeConfirmation
{
    public int TradeId { get; set; }
    public decimal Fee { get; set; }
    public decimal Price { get; set; }
    public decimal Quantity { get; set; }
    public decimal Total { get; set; }
    public DateTime TradeDateTimeUtc { get; set; }
    public Side Side { get; set; }
    public int ExecutionId { get; set; }
    public string Username { get; set; }
    public string InstrumentSymbol { get; set; }
    public string Symbol1 { get; set; }
    public string Symbol2 { get; set; }
}
