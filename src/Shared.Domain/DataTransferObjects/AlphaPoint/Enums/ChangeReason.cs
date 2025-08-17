namespace Shared.Domain.DataTransferObjects.AlphaPoint.Enums;

public enum ChangeReason
{
    Unknown,
    NewInputAccepted,
    NewInputRejected,
    OtherRejected,
    Expired,
    Trade,
    SystemCanceled_NoMoreMarket,
    SystemCanceled_BelowMinimum,
    SystemCanceled_PriceCollar,
    SystemCanceled_MarginFailed,
    SystemCanceled_MarketHalted,
    SystemCanceled_Unkown_NoDoc,
    StopActivated = 13,
    UserModified = 100
}
