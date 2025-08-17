using System.ComponentModel;
using System.Text.Json.Serialization;

namespace Shared.Domain.Models.Legacy;

public class PostalAddress
{
    [JsonPropertyName("type")]
    [Description("Type of the address. Unless specified work type is assumed.")]
    public string Type { get; set; }

    [JsonPropertyName("mailClass")]
    [Description("Classes of mail accepted at the address. Unless specified both is assumed.")]
    public string MailClass { get; set; }

    [JsonPropertyName("isPrimary")]
    [Description("Specifies the address as primary. Default value is false.")]
    public bool IsPrimary { get; set; }

    [JsonPropertyName("agent")]
    [Description("The agent who actually receives the mail. Used in work addresses. Also for 'in care of' or 'c/o'.")]
    public string Agent { get; set; }

    [JsonPropertyName("housename")]
    [Description("Used in places where houses or buildings have names")]
    public string Housename { get; set; }

    [JsonPropertyName("street")]
    [Description("This element also includes the house number and room/apartment/flat/floor number.")]
    public string Street { get; set; }

    [JsonPropertyName("poBox")]
    [Description("Covers actual P.O. boxes, drawers, locked bags, etc.")]
    public string PoBox { get; set; }

    [JsonPropertyName("neighborhood")]
    [Description("This is used to disambiguate a street address when a city contains more than one street with the same name, or to specify a small place whose mail is routed through a larger postal town.")]
    public string Neighborhood { get; set; }

    [JsonPropertyName("city")]
    [Description("Can be city, village, town, borough, etc.")]
    public string City { get; set; }

    [JsonPropertyName("subregion")]
    [Description("Handles administrative districts such as U.S. or U.K. counties that are not used for mail addressing purposes.")]
    public string Subregion { get; set; }

    [JsonPropertyName("region")]
    [Description("A state, province, county (in Ireland), Land (in Germany), departement (in France), etc.")]
    public string Region { get; set; }

    [JsonPropertyName("postalCode")]
    [Description("Postal code. Usually country-wide, but sometimes specific to the city.")]
    public string PostalCode { get; set; }

    [JsonPropertyName("country")]
    [Description("Country")]
    public Country Country { get; set; }

    [JsonPropertyName("formattedAddress")]
    [Description("The full, unstructured postal address.")]
    public string FormattedAddress { get; set; }

    [JsonPropertyName("addressVerification")]
    public AddressVerification AddressVerification { get; set; }
}
