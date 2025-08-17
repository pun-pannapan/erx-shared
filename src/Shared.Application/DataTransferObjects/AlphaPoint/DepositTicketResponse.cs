using Shared.Domain.DataTransferObjects.AlphaPoint.Enums;

namespace Shared.Application.DataTransferObjects.AlphaPoint;

public class DepositTicketResponse
{
    public long TicketNumber { get; set; }
    public ApexDepositTicketStatus Status { get; set; }
    public decimal Amount { get; set; }
    public DateTime LastUpdateDateTime { get; set; }
    public string RequestCode { get; set; }
    public int AssetId { get; set; }
    public string FromAddress { get; set; }
    public string ToAddress { get; set; }
}
