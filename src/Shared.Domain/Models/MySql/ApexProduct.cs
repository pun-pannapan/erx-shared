namespace Shared.Domain.Models.MySql;

public class ApexProduct
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Symbol { get; set; }
    public ProductType ProductType { get; set; }
    public bool IsDisabled { get; set; }
    public bool IsDepositEnabled { get; set; }
    public bool IsWithdrawEnabled { get; set; }
    public int DecimalPlaces { get; set; }
    public decimal TickSize { get; set; }
}

public enum ProductType
{
    Unknown,
    NationalCurrency,
    CryptoCurrency,
    Contract
}
