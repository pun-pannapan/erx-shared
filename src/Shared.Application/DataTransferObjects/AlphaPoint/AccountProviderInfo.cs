namespace Shared.Application.DataTransferObjects.AlphaPoint;

public class AccountProviderInfo
{
    public BalanceConfigProfile BalanceConfigProfile { get; set; }
    public int MessageSequenceNumber { get; set; }
    public int AssetManagerId { get; set; }
    public string AccountProviderTypeString { get; set; }
    public int AssetId { get; set; }
    public string AccountProviderName { get; set; }
    public bool IsEnabled { get; set; }
    public string Config { get; set; }
    public bool IsDefaultDepositProvider { get; set; }
    public bool IsDefaultWithdrawProvider { get; set; }
    public string Action { get; set; }
    public string ProviderMode { get; set; }
    public int AccountProviderId { get; set; }
    public int OMSId { get; set; }
    public bool IsRunning { get; set; }
}
