namespace Shared.Application.DataTransferObjects.AlphaPoint;

public class CreateWithdrawTicketResponse
{
    public string RequestCode { get; set; }
    public long TicketNumber { get; set; }
    public int AccountId { get; set; }
    public decimal Amount { get; set; }
    public decimal FeeAmount { get; set; }
    public DateTime CreatedDateTime { get; set; }
    public string Status { get; set; }
}
