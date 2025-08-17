namespace Shared.Application.DataTransferObjects.AlphaPoint;

public class CreateWithdrawTicketRequest
{
    public string OktaId { get; set; }
    public decimal Amount { get; set; }
    public decimal FeeAmount { get; set; }
    public int ProductId { get; set; }
}
