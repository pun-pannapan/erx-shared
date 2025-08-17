namespace Shared.Domain.Enums;

public enum TransactionReferenceType
{
    Trade,
    Deposit,
    Withdraw,
    Transfer,
    OrderHold,
    WithdrawHold,
    DepositHold,
    MarginHold,
    ManualHold,
    ManualEntry,
    MarginAcquisition,
    MarginRelinquish,
    MarginQuoteHold
}
