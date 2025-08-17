using Shared.Domain.DataTransferObjects.AlphaPoint.Enums;

namespace Shared.Application.DataTransferObjects.AlphaPoint;

public class WithdrawTicketResponse
{
    public int AccountId { get; set; }
    public string AccountName { get; set; }
    public string RequestCode { get; set; }
    public int AssetId { get; set; }
    public string AssetName { get; set; }
    public decimal Amount { get; set; }
    public decimal FeeAmt { get; set; }
    public ApexWithdrawTicketStatus Status { get; set; }
    public long TicketNumber { get; set; }
    public DateTime LastUpdateDateTime { get; set; }
    public string ToAddress { get; set; }
}
