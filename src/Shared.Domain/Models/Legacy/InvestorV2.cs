using Shared.Domain.Attributes;

namespace Shared.Domain.Models.Legacy;

[DatabaseName("exchange")]
[ContainerName("investors-v2")]
public class InvestorV2 : IBaseModel
{
    public string Id { get; set; }
    public string OktaId { get; set; }
    public string PrimaryEmailAddress { get; set; }
    public string NameEn { get; set; }
    public string NameTh { get; set; }
    public int ApexUserId { get; set; }
    public string ApexUsername { get; set; }
    public string ApexEmailAddress { get; set; }
    public bool ApexEmailAddressVerified { get; set; }
    public bool ApexUse2Fa { get; set; }
    public int ApexPrimaryAccountId { get; set; }
    public string ApexPrimaryAccountName { get; set; }
    public int ApexPrimaryAccountVerificationLevel { get; set; }
    public bool ApexPrimaryAccountFrozen { get; set; }
    public int ApexPrimaryAccountLoyaltyProductId { get; set; }
    public bool ApexPrimaryAccountLoyaltyEnabled { get; set; }
    public List<int> ApexAccountIds { get; set; }
}
