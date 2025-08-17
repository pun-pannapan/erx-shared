namespace Shared.Domain.Models.MySql;

public class ApexDailyReconciliationReport
{
    public string OktaId { get; set; }
    public string EmailAddress { get; set; }
    public int AccountId { get; set; }
    public decimal PreviousBalance { get; set; }
    public decimal Deposit { get; set; }
    public decimal Withdraw { get; set; }
    public decimal WithdrawalFee { get; set; }
    public decimal Buy { get; set; }
    public decimal Sell { get; set; }
    public decimal Fee { get; set; }
    public decimal CurrentBalance { get; set; }
    public decimal TransferOut { get; set; }
    public decimal TransferIn { get; set; }
}
