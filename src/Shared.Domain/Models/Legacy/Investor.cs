using Newtonsoft.Json;
using Shared.Domain.Attributes;
using Shared.Domain.Enums;
using System.Text.Json.Serialization;

namespace Shared.Domain.Models.Legacy;

[DatabaseName("exchange")]
[ContainerName("investors")]
public class Investor : IBaseModel
{
    public string Id { get; set; }
    public string OktaId { get; set; }
    public bool IsKycCompleted { get; set; }
    public bool IsSubmitConfirmed { get; set; }
    public long? SubmitConfirmedDateTime { get; set; }
    public string SourceOfIncome { get; set; }
    public bool IsCorporate { get; set; }
    public string CorporateNameEn { get; set; }
    public string CorporateNameTh { get; set; }
    public string FullName { get; set; }
    public string GivenName { get; set; }
    public string AdditionalName { get; set; }
    public string FamilyName { get; set; }
    public string Nationality { get; set; }
    public string Education { get; set; }
    public string Occupation { get; set; }
    public string OccupationDescription { get; set; }
    public string BusinessType { get; set; }
    public string BusinessTypeDescription { get; set; }
    public string CompanyName { get; set; }
    public bool IsRejectEmailSent { get; set; }
    public bool IsRiskLevel3 { get; set; }
    public int RiskLevel { get; set; }
    public string RejectReason { get; set; }
    public long? AccountOpenedDate { get; set; }
    public long? AccountClosedDate { get; set; }
    public long? DateOfBirth { get; set; }
    public string ThailandIdCardName { get; set; }
    public string ThailandIdCardLastName { get; set; }
    public List<BankAccount> BankAccounts { get; set; }
    public List<EmailAddress> EmailAddresses { get; set; }
    public ThailandIdCard ThailandIdCard { get; set; }
    public Passport Passport { get; set; }
    public string CorporateTaxId { get; set; }
    public Spouse SpouseContact { get; set; }
    public string NamePrefix { get; set; }
    public PhoneNumber MobilePhone { get; set; }
    public PostalAddress OtherAddress { get; set; }
    public PostalAddress BusinessAddress { get; set; }
    public SuitabilityTest SuitabilityTest { get; set; }

    [System.Text.Json.Serialization.JsonConverter(typeof(JsonStringEnumConverter))]
    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public CustomerType? InvestorType { get; set; }

    [System.Text.Json.Serialization.JsonConverter(typeof(JsonStringEnumConverter))]
    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public CustomerStatus? CustomerStatus { get; set; }

    public Country ResidenceCountry { get; set; }

    [Newtonsoft.Json.JsonIgnore]
    public DateTime? ActualAccountOpenedDateTime => AccountOpenedDate.HasValue
        ? new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc).AddSeconds(AccountOpenedDate!.Value)
        : default;

    [Newtonsoft.Json.JsonIgnore]
    public DateTime? ActualDateOfBirth => DateOfBirth.HasValue
        ? new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc).AddSeconds(DateOfBirth!.Value)
        : default;

    [Newtonsoft.Json.JsonIgnore]
    public DateTime? ActualSubmitConfirmedDateTime => SubmitConfirmedDateTime.HasValue
        ? new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc).AddSeconds(SubmitConfirmedDateTime!.Value)
        : default;
}

public class BankAccount
{
    public string BankName { get; set; }
    public string AccountNumber { get; set; }
    public string AccountName { get; set; }
    public string BankCode { get; set; }
    public string BankShortName { get; set; }
    public string Country { get; set; }
    public string BankBranchCode { get; set; }
    public bool IsPrimary { get; set; }
    public string SwiftCode { get; set; }
}

public class EmailAddress
{
    public string Address { get; set; }
    public object DisplayName { get; set; }
    public object Label { get; set; }
    public object Type { get; set; }
    public bool IsPrimary { get; set; }
}

public class Passport
{
    public object PassportType { get; set; }
    public string CountryCode { get; set; }
    public string PassportNumber { get; set; }
    public object Nationality { get; set; }
    public string Surname { get; set; }
    public string GivenName { get; set; }
    public string Sex { get; set; }
    public string DateOfBirth { get; set; }
    public string DateOfExpiry { get; set; }
    public object DateOfIssue { get; set; }
    public object PlaceOfBirth { get; set; }
    public object PlaceOfIssue { get; set; }
    public object IssuingAuthority { get; set; }
    public string ReferenceId { get; set; }
}


public class ThailandIdCard
{
    public Front Front { get; set; }
    public Back Back { get; set; }
}

public class Front
{
    [JsonProperty("idNumber")]
    [JsonPropertyName("id_number")]
    public string IdNumber { get; set; }

    [JsonProperty("nameTh")]
    [JsonPropertyName("name_th")]
    public string NameTh { get; set; }

    [JsonProperty("firstNameEn")]
    [JsonPropertyName("first_name_en")]
    public string FirstNameEn { get; set; }

    [JsonProperty("lastNameEn")]
    [JsonPropertyName("last_name_en")]
    public string LastNameEn { get; set; }

    [JsonProperty("dateOfBirthTh")]
    [JsonPropertyName("date_of_birth_th")]
    public string DateOfBirthTh { get; set; }

    [JsonProperty("dateOfBirthEn")]
    [JsonPropertyName("date_of_birth_en")]
    public string DateOfBirthEn { get; set; }

    [JsonProperty("religionTh")]
    [JsonPropertyName("religion_th")]
    public string ReligionTh { get; set; }

    [JsonProperty("addressTh")]
    [JsonPropertyName("address_th")]
    public string AddressTh { get; set; }

    [JsonProperty("dateOfIssueTh")]
    [JsonPropertyName("date_of_issue_th")]
    public string DateOfIssueTh { get; set; }

    [JsonProperty("dateOfIssueEn")]
    [JsonPropertyName("date_of_issue_en")]
    public string DateOfIssueEn { get; set; }

    [JsonProperty("dateOfExpiryTh")]
    [JsonPropertyName("date_of_expiry_th")]
    public string DateOfExpiryTh { get; set; }

    [JsonProperty("dateOfExpiryEn")]
    [JsonPropertyName("date_of_expiry_en")]
    public string DateOfExpiryEn { get; set; }

    [JsonProperty("serialNumber")]
    [JsonPropertyName("serial_number")]
    public string SerialNumber { get; set; }

    [JsonProperty("portrait")]
    [JsonPropertyName("portrait")]
    public string Portrait { get; set; }

    [JsonProperty("confidence")]
    [JsonPropertyName("confidence")]
    public Dictionary<string, double> Confidence { get; set; }
}

public class Back
{
    public string Laser { get; set; }
}

public class Spouse
{
    public string GivenName { get; set; }
    public string AdditionalName { get; set; }
    public string FamilyName { get; set; }
}

public class PhoneNumber
{
    public string Type { get; set; }
    public string Uri { get; set; }
    public bool IsPrimary { get; set; }
    public string Text { get; set; }
}

public class SuitabilityTest
{
    public int? Score { get; set; }
}
