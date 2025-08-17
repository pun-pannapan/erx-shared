using Shared.Domain.DataTransferObjects.AlphaPoint.Enums;

namespace Shared.Application.DataTransferObjects.AlphaPoint;

public class TradeTicketResponse
{
    public int ExecutionId { get; set; }
    public DateTime TradeTime { get; set; }
    public Side Side { get; set; }
    public int InstrumentId { get; set; }
    public decimal Price { get; set; }
    public decimal Quantity { get; set; }
    public decimal Fee { get; set; }
    public int FeeProductId { get; set; }
}
