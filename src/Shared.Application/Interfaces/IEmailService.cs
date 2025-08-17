using Shared.Domain.DataTransferObjects.Emails;

namespace Shared.Application.Interfaces;

public interface IEmailService
{
    Task<bool> SendApiKeyEmailAsync(string toEmail, string organizationId, string apiKey);
    Task<bool> SendCancelWithdrawTicketAsync(CancelWithdrawTicket request);
    Task<bool> SendTemplateEmailAsync(string fromEmail, string templateId, string toEmail, object parameters = null, string fromName = null);
    Task<bool> SendTemplateEmailAsync(string fromName, string fromEmail, string templateId, object parameters, params string[] toEmails);
    Task<bool> SendDefaultTemplateEmailAsync(string templateId, string toEmail, object parameters = null);
    Task<bool> SendRejectApplicationEmailAsync(string toEmail, string fullName);
    Task<bool> SendMonthlyOutstandingAssetsAsync(string toEmail, string datetime, Stream stream);
    Task<bool> SendEmailAsync(string subject, string content, params string[] toEmails);
    Task<bool> SendTradeConfirmationAsync(string toEmail, string name, string datetime, Stream stream);
}
