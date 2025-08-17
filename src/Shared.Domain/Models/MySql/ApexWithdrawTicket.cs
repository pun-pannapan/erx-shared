namespace Shared.Domain.Models.MySql;

public class ApexWithdrawHistory
{
    public int TotalRecords { get; set; }
    public List<ApexWithdrawTicket> Tickets { get; set; }
}

public class ApexWithdrawTicket
{
    public int AssetManagerId { get; set; }
    public int AccountId { get; set; }
    public string AccountName { get; set; }
    public int AssetId { get; set; }
    public string AssetName { get; set; }
    public decimal Amount { get; set; }
    public decimal NotionalValue { get; set; }
    public int NotionalProductId { get; set; }
    public string TemplateForm { get; set; }
    public string TemplateFormType { get; set; }
    public int OMSId { get; set; }
    public string RequestCode { get; set; }
    public string RequestIP { get; set; }
    public int RequestUserId { get; set; }
    public string RequestUserName { get; set; }
    public int OperatorId { get; set; }
    public string Status { get; set; }
    public decimal FeeAmt { get; set; }
    public int UpdatedByUser { get; set; }
    public string UpdatedByUserName { get; set; }
    public int TicketNumber { get; set; }
    public string WithdrawTransactionDetails { get; set; }
    public object RejectReason { get; set; }
    public DateTime CreatedTimestamp { get; set; }
    public DateTime LastUpdateTimestamp { get; set; }
    public long CreatedTimestampTick { get; set; }
    public long LastUpdateTimestampTick { get; set; }
    public object[] Attachments { get; set; }
    public object[] AuditLog { get; set; }
}
