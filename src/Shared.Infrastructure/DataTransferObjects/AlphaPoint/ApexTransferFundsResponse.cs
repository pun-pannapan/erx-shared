using Shared.Application.Converters;
using System.Text.Json.Serialization;

namespace Shared.Infrastructure.DataTransferObjects.AlphaPoint;

internal class ApexTransferFundsResponse
{
    public int TransferId { get; set; }
    public int SenderAccountId { get; set; }
    public string SenderUserName { get; set; }
    public int ReceiverAccountId { get; set; }
    public string ReceiverUserName { get; set; }
    public int ProductId { get; set; }
    public decimal Amount { get; set; }
    public string Notes { get; set; }
    [JsonPropertyName("OMSId")]
    public int OmsId { get; set; }
    public string Reason { get; set; }
    public string TransferState { get; set; }
    [JsonConverter(typeof(TicksToDateTimeConverter))]
    public DateTime CreatedTimeInTicks { get; set; }
    [JsonConverter(typeof(TicksToDateTimeConverter))]
    public DateTime LastUpdatedTimeInTicks { get; set; }
    public string UniqueClientTransactionId { get; set; }
    public int InvoiceId { get; set; }
    public int NotionalValue { get; set; }
    public int NotionalProductId { get; set; }
}
