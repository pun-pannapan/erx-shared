namespace Shared.Domain.Models.MySql;

public class WithdrawTemplateForm
{
    public string TemplateType { get; set; }
    public string ExternalAddress { get; set; }
    public decimal Amount { get; set; }
}
