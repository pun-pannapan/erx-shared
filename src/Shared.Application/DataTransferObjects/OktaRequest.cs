using Shared.Domain.Models.Legacy;
using System.Text.Json.Serialization;

namespace Shared.Application.DataTransferObjects;

public abstract class OktaRequest
{
    [JsonIgnore]
    public string OktaId { get; set; }
    [JsonIgnore]
    public string EmailAddress { get; set; }
    [JsonIgnore]
    public string InvestorId { get; set; }
    [JsonIgnore]
    public string InvestorGuid { get; set; }
    [JsonIgnore]
    public Investor Investor { get; set; }
}
