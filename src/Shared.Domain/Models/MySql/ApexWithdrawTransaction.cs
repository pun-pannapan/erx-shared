namespace Shared.Domain.Models.MySql;

public class ApexWithdrawTransaction
{
    public int WithdrawTicketId { get; set; }
    public int AccountId { get; set; }
    public int ProductId { get; set; }
    public decimal Amount { get; set; }
    public decimal FeeAmount { get; set; }
    public string RequestCode { get; set; }
    public long Tick { get; set; }
    public WithdrawTransactionDetail WithdrawTransactionDetail { get; set; }
    public WithdrawTemplateForm WithdrawTemplateForm { get; set; }
}
