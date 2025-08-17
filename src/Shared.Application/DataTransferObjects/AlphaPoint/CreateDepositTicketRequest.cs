namespace Shared.Application.DataTransferObjects.AlphaPoint;

public class CreateDepositTicketRequest
{
    public string AssetName { get; set; }
    public decimal Amount { get; set; }
    public string OktaId { get; set; }
}
