using Shared.Domain.DataTransferObjects.AlphaPoint.Enums;

namespace Shared.Domain.Models.MySql;

public class OrderByState
{
    public int AccountId { get; set; }
    public int OrderId { get; set; }
    public int InstrumentId { get; set; }
    public State OrderState { get; set; }
    public ChangeReason StateChangedReason { get; set; }
    public OrderType OrderType { get; set; }
    public Side Side { get; set; }
    public decimal OriginalQuantity { get; set; }
    public decimal ExecutedQuantity { get; set; }
    public decimal DisplayQuantity { get; set; }
    public decimal Price { get; set; }
    public decimal StopPrice { get; set; }
    public decimal LastTradePrice { get; set; }
    public DateTime ReceiveDateTime { get; set; }
    public DateTime TimeStamp { get; set; }
    public DateTime LastUpdatedDateTime { get; set; }
    public string IpAddress { get; set; }
}
