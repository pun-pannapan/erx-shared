namespace Shared.Infrastructure.DataTransferObjects.AlphaPoint;

public class ApexCreateWithdrawTicketResponse
{
    public bool Result { get; set; }
    public string ErrorMsg { get; set; }
    public int ErrorCode { get; set; }
    public string Detail { get; set; }
}
