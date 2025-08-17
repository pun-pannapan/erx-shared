using Shared.Domain.DataTransferObjects.AlphaPoint.Enums;
using System.Text.Json.Serialization;

namespace Shared.Domain.Models;

public class TaxInvoice
{
    public int AccountId { get; set; }
    public string Symbol { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public Side Side { get; set; }
    public int ExecutionId { get; set; }
    public decimal Quantity { get; set; }
    public decimal Price { get; set; }
    public decimal Amount { get; set; }
    public int FeeProductId { get; set; }
    public decimal Fee { get; set; }
    public decimal FeeExcludeVat { get; set; }
    public decimal FeeVat { get; set; }
    public decimal NetAmount { get; set; }
}
