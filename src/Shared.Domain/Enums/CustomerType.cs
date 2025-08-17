namespace Shared.Domain.Enums;

public enum CustomerType
{
    Individual = 1,
    Institution = 2,
    IndividualInvestorDomestic = 11,
    IndividualInvestorForeign = 12,
    JuristicInvestorDomestic = 21,
    JuristicInvestorForeign = 22,
    InstitutionInvestorDomestic = 31,
    InstitutionInvestorForeign = 32,
    DealerDomestic = 41,
    DealerForeign = 42,
    BrokerDomestic = 51,
    BrokerForeign = 52,
    ExchangeDomestic = 61,
    ExchangeForeign = 62,
    OtherDomestic = 91,
    OtherForeign = 92
}
