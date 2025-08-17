namespace Shared.Domain.DataTransferObjects.AlphaPoint.Enums;

public enum ApexWithdrawTicketStatus
{
    New,
    AdminProcessing,
    Accepted,
    Rejected,
    SystemProcessing,
    FullyProcessed,
    Failed,
    Pending,
    Pending2Fa,
    AutoAccepted,
    Delayed,
    UserCancelled,
    AdminCancelled,
    AmlProcessing,
    AmlAccepted,
    AmlRejected,
    AmlFailed,
    LimitsAccepted,
    LimitsRejected,
    Submitted,
    Confirmed,
    ManuallyConfirmed,
    Confirmed2Fa
}
