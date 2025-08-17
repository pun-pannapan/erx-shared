namespace Shared.Domain.Models.MySql;

public class ApexInstrument
{
    public int Id { get; set; }
    public string Symbol { get; set; }
    public int Product1Id { get; set; }
    public string Product1Symbol { get; set; }
    public int Product2Id { get; set; }
    public string Product2Symbol { get; set; }
    public bool IsDisabled { get; set; }
}
