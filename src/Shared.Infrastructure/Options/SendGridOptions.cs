namespace Shared.Infrastructure.Options;

public class SendGridOptions
{
    public string ApiKey { get; set; }
    public string FromEmail { get; set; }
    public string FromName { get; set; }
    public string PendingInvestorNotificationTemplateId { get; set; }
    public string IdentityVerificationSuccessTemplateId { get; set; }
    public string TradeConfirmationTemplateId { get; set; }
    public string RenewKycTemplateId { get; set; }
    public string RejectEmailTemplateId { get; set; }
    public string ExternalApiKeyTemplateId { get; set; }
    public string CancelWithdrawTemplateId { get; set; }
    public string CustomerHoldingTemplateId { get; set; }
    public string RenewKycUrl { get; set; }
}
