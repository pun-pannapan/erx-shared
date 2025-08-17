namespace Shared.Domain.Enums;

public enum DepositTicketStatus
{
    New,
    AdminProcessing,
    Accepted,
    Rejected,
    SystemProcessing,
    FullyProcessed,
    Failed,
    Pending,
    Confirmed,
    AmlProcessing,
    AmlAccepted,
    AmlRejected,
    AmlFailed,
    LimitsAccepted,
    LimitsRejected
}
