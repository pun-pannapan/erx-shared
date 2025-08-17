namespace Shared.Domain.Models;

public class WithdrawTaxInvoice
{
    public string Description { get; set; }
    public string RequestCode { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public decimal Amount { get; set; }
    public decimal VatAmount { get; set; }
    public decimal NetAmount { get; set; }
}
