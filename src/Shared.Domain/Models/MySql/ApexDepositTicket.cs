namespace Shared.Domain.Models.MySql;

public class ApexDepositHistory
{
    public int TotalRecords { get; set; }
    public List<ApexDepositTicket> Tickets { get; set; }
}

public class ApexDepositTicket
{
    public int AssetManagerId { get; set; }
    public int AccountId { get; set; }
    public int AssetId { get; set; }
    public string AccountName { get; set; }
    public string AssetName { get; set; }
    public decimal Amount { get; set; }
    public decimal NotionalValue { get; set; }
    public int NotionalProductId { get; set; }
    public int OMSId { get; set; }
    public string RequestCode { get; set; }
    public string ReferenceId { get; set; }
    public string RequestIP { get; set; }
    public int RequestUser { get; set; }
    public string RequestUserName { get; set; }
    public int OperatorId { get; set; }
    public string Status { get; set; }
    public decimal FeeAmt { get; set; }
    public int UpdatedByUser { get; set; }
    public string UpdatedByUserName { get; set; }
    public int TicketNumber { get; set; }
    public string DepositInfo { get; set; }
    public string RejectReason { get; set; }
    public DateTime CreatedTimestamp { get; set; }
    public DateTime LastUpdateTimeStamp { get; set; }
    public long? CreatedTimestampTick { get; set; }
    public long? LastUpdateTimeStampTick { get; set; }
    public object[] Comments { get; set; }
    public object[] Attachments { get; set; }
    public ApexDepositInfo DepositInfoObject { get; set; }
}

public class ApexDepositInfo
{
    public string AccountProviderName { get; set; }
    public string TXId { get; set; }
    public string FromAddress { get; set; }
    public string ToAddress { get; set; }
}
