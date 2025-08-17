namespace Shared.Domain.Models.MySql;

public class TransferTransaction
{
    public int TransferId { get; set; }
    public int SenderAccountId { get; set; }
    public int ReceiverAccountId { get; set; }
    public int ProductId { get; set; }
    public decimal Amount { get; set; }
    public long Tick { get; set; }
}
