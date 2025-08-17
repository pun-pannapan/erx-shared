namespace Shared.Application.DataTransferObjects.AlphaPoint;

public class NegativeBalanceResponse
{
    public int AccountId { get; set; }
    public string AccountName { get; set; }
    public int ProductId { get; set; }
    public string Symbol { get; set; }
    public decimal Balance { get; set; }
    public decimal Hold { get; set; }
    public decimal Available { get; set; }
    public decimal UsdValue { get; set; }
}
