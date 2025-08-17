using Microsoft.Extensions.Options;
using SendGrid;
using SendGrid.Helpers.Mail;
using Serilog;
using Shared.Application.Interfaces;
using Shared.Domain.DataTransferObjects.Emails;
using Shared.Infrastructure.Options;
using System.Net;

namespace Shared.Infrastructure.Services;

internal class SendGridEmailService : IEmailService
{
    private readonly ISendGridClient _client;
    private readonly ILogger _logger;
    private readonly SendGridOptions _options;

    public SendGridEmailService(ISendGridClient client, ILogger logger, IOptions<SendGridOptions> options)
    {
        _client = client;
        _logger = logger;
        _options = options.Value;
    }

    public async Task<bool> SendApiKeyEmailAsync(string toEmail, string organizationId, string apiKey)
    {
        var result = await SendTemplateEmailAsync(_options.FromEmail, _options.ExternalApiKeyTemplateId, toEmail, new
        {
            email = toEmail,
            organizationId = organizationId,
            apiKey = apiKey
        }, "ERX Tech Team");
        return result;
    }

    public async Task<bool> SendCancelWithdrawTicketAsync(CancelWithdrawTicket request)
    {
        var result = await SendTemplateEmailAsync(_options.FromEmail, _options.CancelWithdrawTemplateId, request.ToEmail, new
        {
            withdrawThbId = request.WithdrawThbId,
            withdrawDate = request.WithdrawDate,
            bankNameEn = request.BankNameEn,
            bankNameTh = request.BankNameTh,
            bankBranchCode = request.BankBranchCode,
            bankBranchNameEn = request.BankBranchNameEn,
            bankBranchNameTh = request.BankBranchNameTh,
            accountNumber = request.AccountNumber,
            accountName = request.AccountName,
            withdrawThbAmount = request.WithdrawThbAmount
        }, _options.FromName);

        return result;
    }

    public async Task<bool> SendTemplateEmailAsync(string fromEmail, string templateId, string toEmail, object parameters = null, string fromName = null)
    {
        _logger
            .ForContext("Emails", toEmail, true)
            .Information("Sending email");
        var message = MailHelper.CreateSingleTemplateEmail(
            new EmailAddress(fromEmail, fromName),
            new EmailAddress(toEmail),
            templateId,
            parameters);
        var response = await _client.SendEmailAsync(message);
        if (response.IsSuccessStatusCode) return response.StatusCode == HttpStatusCode.Accepted;

        var m = await response.Body.ReadAsStringAsync();
        _logger.Error("Send email error - {Message}", m);
        return response.StatusCode == HttpStatusCode.Accepted;
    }

    public async Task<bool> SendTemplateEmailAsync(string fromName, string fromEmail, string templateId, object parameters, params string[] toEmails)
    {
        if (!toEmails.Any())
        {
            _logger.Warning("No emails was found");
            return false;
        }

        _logger
            .ForContext("Emails", toEmails, true)
            .Information("Sending email");
        var message = new SendGridMessage
        {
            TemplateId = templateId,
            From = new EmailAddress(fromEmail, fromName)
        };
        message.AddTos(toEmails.Select(e => new EmailAddress(e)).ToList());
        message.SetTemplateData(parameters);
        var response = await _client.SendEmailAsync(message);
        return response.StatusCode == HttpStatusCode.Accepted;
    }

    public async Task<bool> SendDefaultTemplateEmailAsync(string templateId, string toEmail, object parameters = null)
    {
        return await SendTemplateEmailAsync(_options.FromEmail, templateId, toEmail, parameters, _options.FromName);
    }

    public async Task<bool> SendRejectApplicationEmailAsync(string toEmail, string fullName)
    {
        return await SendDefaultTemplateEmailAsync(_options.RejectEmailTemplateId, toEmail, new { fullName });
    }

    public async Task<bool> SendMonthlyOutstandingAssetsAsync(string toEmail, string datetime, Stream stream)
    {
        var message = new SendGridMessage
        {
            TemplateId = _options.CustomerHoldingTemplateId,
            From = new EmailAddress(_options.FromEmail, "ERX Notification"),
        };
        var parameters = new
        {
            email = toEmail
        };
        message.AddTo(toEmail);
        message.SetTemplateData(parameters);
        await message.AddAttachmentAsync($"OutstandingAssetsReport-{datetime}.pdf", stream, "application/pdf", "attachment", $"1234_{DateTime.UtcNow:yyyy-MM-dd}");
        var response = await _client.SendEmailAsync(message);
        var content = await response.Body.ReadAsStringAsync();
        return response.StatusCode == HttpStatusCode.Accepted;
    }

    public async Task<bool> SendEmailAsync(string subject, string content, params string[] toEmails)
    {
        if (!toEmails.Any())
        {
            _logger.Warning("No emails was found");
            return false;
        }

        _logger
            .ForContext("Emails", toEmails, true)
            .Information("Sending email");

        var message = new SendGridMessage
        {
            From = new EmailAddress(_options.FromEmail, "ERX Notification"),
            Subject = subject,
            HtmlContent = content,
            PlainTextContent = content
        };
        message.AddTos(toEmails.Select(e => new EmailAddress(e)).ToList());
        var response = await _client.SendEmailAsync(message);
        return response.StatusCode == HttpStatusCode.Accepted;
    }

    public async Task<bool> SendTradeConfirmationAsync(string toEmail, string name, string datetime, Stream stream)
    {
        var message = new SendGridMessage
        {
            TemplateId = _options.TradeConfirmationTemplateId,
            From = new EmailAddress("do-not-reply@er-x.io", "ERX Notification"),
        };
        var parameters = new
        {
            fullName = name,
            yesterdayDate = datetime
        };
        message.AddTo(toEmail);
        message.SetTemplateData(parameters);
        await message.AddAttachmentAsync("DailyTradeConfirmationReport.pdf", stream, "application/pdf", "attachment", $"1234_{DateTime.UtcNow:yyyy-MM-dd}");
        var response = await _client.SendEmailAsync(message);
        var content = await response.Body.ReadAsStringAsync();
        return response.StatusCode == HttpStatusCode.Accepted;
    }

}
