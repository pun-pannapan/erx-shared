namespace Shared.Application.DataTransferObjects.AlphaPoint;

public class BalanceConfigProfile
{
    public int MinimumHotWalletBalance { get; set; }
    public string MinimumHotWalletType { get; set; }
    public int MaximumHotWalletBalance { get; set; }
    public string MaximumHotWalletType { get; set; }
    public int HotWalletReserveOverMinimum { get; set; }
    public string ReserveType { get; set; }
    public bool AutoReduceHotBalance { get; set; }
    public int AggregateBalanceMismatchThreshold { get; set; }
    public string MismatchThresholdType { get; set; }
    public bool IsEnabled { get; set; }
}
