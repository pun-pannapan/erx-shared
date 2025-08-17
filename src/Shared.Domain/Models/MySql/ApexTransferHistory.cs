namespace Shared.Domain.Models.MySql;

public class ApexTransferHistory
{
    public int TotalRecords { get; set; }
    public List<ApexTransferTicket> Tickets { get; set; }
}

public class ApexTransferTicket
{
    public int TransferId { get; set; }
    public int SenderAccountId { get; set; }
    public string SenderUserName { get; set; }
    public int ReceiverAccountId { get; set; }
    public string ReceiverUserName { get; set; }
    public int ProductId { get; set; }
    public decimal Amount { get; set; }
    public string Notes { get; set; }
    public int OMSId { get; set; }
    public string Reason { get; set; }
    public string TransferState { get; set; }
    public long CreatedTimeInTicks { get; set; }
    public long LastUpdatedTimeInTicks { get; set; }
}
