using Shared.Domain.DataTransferObjects.AlphaPoint.Enums;

namespace Shared.Application.DataTransferObjects.AlphaPoint;

public class TransferTicketResponse
{
    public int TransferId { get; set; }
    public string SenderUserName { get; set; }
    public string ReceiverUserName { get; set; }
    public int ProductId { get; set; }
    public string Symbol { get; set; }
    public decimal Amount { get; set; }
    public ApexTransferState TransferState { get; set; }
    public DateTime LastUpdatedDateTime { get; set; }
}
