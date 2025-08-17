using Shared.Domain.Enums;
using System.Text.Json.Serialization;

namespace Shared.Domain.Models.MySql;

public class AccountTransactionMessage
{
    public AccountTransactionMessageHeader Header { get; set; }
    public int TransactionId { get; set; }
    public int AccountId { get; set; }
    public int CounterpartyAccountId { get; set; }
    public int ProductId { get; set; }
    public decimal CR { get; set; }
    public decimal DR { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public TransactionType TransactionType { get; set; }
    public int TransactionReferenceId { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public TransactionReferenceType TransactionReferenceType { get; set; }
    public decimal Balance { get; set; }
}

public class AccountTransactionMessageHeader
{
    public int Size { get; set; }
    public int MessageType { get; set; }
    public int ClientSequenceId { get; set; }
    public int ClientUserId { get; set; }
    public int AssignedInputId { get; set; }
    public string Status { get; set; }
    public int ExchangeId { get; set; }
    public long TimeStamp { get; set; }
    public int RejectReason { get; set; }
}
