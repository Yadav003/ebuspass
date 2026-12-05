using System.Net;
using System.Net.Mail;
using ebuspass_Backend.Application;

namespace ebuspass_Backend.Infrastructure.Email;

public sealed class SmtpEmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<SmtpEmailService> _logger;

    public SmtpEmailService(
        IConfiguration configuration,
        ILogger<SmtpEmailService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SendAccountActivationAsync(
        string email,
        string fullName,
        string activationLink,
        CancellationToken cancellationToken)
    {
        var host = _configuration["Smtp:Host"];
        var portText = _configuration["Smtp:Port"];
        var username = _configuration["Smtp:Username"];
        var password = _configuration["Smtp:Password"];
        var from = _configuration["Smtp:From"];

        if (string.IsNullOrWhiteSpace(host) ||
            string.IsNullOrWhiteSpace(portText) ||
            string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password) ||
            string.IsNullOrWhiteSpace(from))
        {
            throw new EmailDeliveryException(
                "Email service is not configured. Complete the SMTP settings before registration.");
        }

        if (!int.TryParse(portText, out var port))
            throw new EmailDeliveryException("The SMTP port configuration is invalid.");

        using var client = new SmtpClient(host, port)
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(username, password)
        };

        using var message = new MailMessage
        {
            From = new MailAddress(from),
            Subject = "Activate your EbusPass account",
            Body =
                $"Hello {fullName},{Environment.NewLine}{Environment.NewLine}" +
                $"Activate your account by opening this link:{Environment.NewLine}{activationLink}" +
                $"{Environment.NewLine}{Environment.NewLine}This link is time-limited.",
            IsBodyHtml = false
        };
        message.To.Add(email);

        try
        {
            await client.SendMailAsync(message, cancellationToken);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "SMTP activation email delivery failed");
            throw new EmailDeliveryException(
                "Account activation email could not be sent.");
        }
    }
}
