namespace Shared.Infrastructure.DataTransferObjects.AlphaPoint;

internal class ApexCreateDepositTicketResponse
{
    public bool Success { get; set; }
    public string RequestCode { get; set; }
    public int TicketNumber { get; set; }
    public string ReferenceId { get; set; }
}
