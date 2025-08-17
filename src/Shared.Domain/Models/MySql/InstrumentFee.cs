namespace Shared.Domain.Models.MySql;

public class InstrumentFee
{
    public int AccountId { get; set; }
    public int InstrumentId { get; set; }
    public decimal FeePercentage { get; set; }
}
