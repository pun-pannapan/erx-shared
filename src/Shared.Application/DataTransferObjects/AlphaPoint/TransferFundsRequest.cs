namespace Shared.Application.DataTransferObjects.AlphaPoint;

public class TransferFundsRequest
{
    public int SenderAccountId { get; set; }
    public int ReceiverAccountId { get; set; }
    public string Token { get; set; }
    public decimal Amount { get; set; }
    public string Notes { get; set; }
}
