namespace Shared.Domain.Models.MySql;

public class LoyaltyFeeProduct
{
    public int ProductId { get; set; }
    public string FullName { get; set; }
    public string Symbol { get; set; }
    public decimal DiscountPercentage { get; set; }
}
