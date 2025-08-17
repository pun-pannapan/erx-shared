using System.Text.Json.Serialization;

namespace Shared.Domain.Models.MySql;

public class AssetManagerAccountState
{
    public int AccountId { get; set; }
    public List<AssetManagerAccountStateInfo> AssetManagerAccountStateInfo { get; set; }
}

public class AssetManagerAccountStateInfo
{
    [JsonPropertyName("v")]
    public StateInfo StateInfo { get; set; }
}

public class StateInfo
{
    public object[] Holds { get; set; }
    public int AssetId { get; set; }
    public List<Balance> Balances { get; set; }
    public bool IsFrozen { get; set; }
    public int AccountId { get; set; }
    public decimal TotalHold { get; set; }
    public decimal TotalBalance { get; set; }
    public int MessageVersion { get; set; }
    public int MessageSequenceNumber { get; set; }
}

public class Balance
{
    [JsonPropertyName("v")]
    public BalanceInfo BalanceInfo { get; set; }
}

public class BalanceInfo
{
    public int AssetId { get; set; }
    public int AccountId { get; set; }
    public int SequenceId { get; set; }
    public string[] DepositInfos { get; set; }
    public decimal BalanceAmount { get; set; }
    public decimal TotalReceived { get; set; }
    public object[] DepositReceivedTxIds { get; set; }
    public object[] WithdrawConfirmedTxIds { get; set; }
    public object[] WithdrawSubmittedTxIds { get; set; }
}
