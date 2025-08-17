namespace Shared.Domain.DataTransferObjects.Emails;

public class CancelWithdrawTicket
{
    public string ToEmail { get; set; }
    public string WithdrawThbId { get; set; }
    public string WithdrawDate { get; set; }
    public string BankNameTh { get; set; }
    public string BankNameEn { get; set; }
    public string BankBranchCode { get; set; }
    public string BankBranchNameTh { get; set; }
    public string BankBranchNameEn { get; set; }
    public string AccountNumber { get; set; }
    public string AccountName { get; set; }
    public string WithdrawThbAmount { get; set; }
}
