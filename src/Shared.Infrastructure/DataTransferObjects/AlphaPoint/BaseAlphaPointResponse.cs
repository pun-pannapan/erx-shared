namespace Shared.Infrastructure.DataTransferObjects.AlphaPoint;

internal class BaseAlphaPointResponse<T>
{
    public bool Result { get; set; }
    public string ErrorMsg { get; set; }
    public int ErrorCode { get; set; }
    public string Detail { get; set; }
    public T Data { get; set; }
}
