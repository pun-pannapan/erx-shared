using Shared.Domain.DataTransferObjects.AlphaPoint.Enums;

namespace Shared.Application.DataTransferObjects.AlphaPoint;

public class UpdateWithdrawTicketRequest
{
    public int AccountId { get; set; }
    public string RequestCode { get; set; }
    public decimal? FeeAmount { get; set; }
    public ApexWithdrawTicketStatus? Status { get; set; }
}
