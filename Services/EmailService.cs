using System.Net;
using System.Net.Mail;
using backendCoreNet.Helpers;
using Microsoft.Extensions.Options;

namespace backendCoreNet.Services;

public class EmailService : IEmailService
{
    private readonly SmtpSettings _smtp;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IOptions<SmtpSettings> smtpOptions, ILogger<EmailService> logger)
    {
        _smtp = smtpOptions.Value;
        _logger = logger;
    }

    public async Task SendAsync(string toEmail, string subject, string htmlBody)
    {
        // MODE LOG: SMTP belum diatur -> tulis isi email ke terminal, tidak mengirim apa pun
        if (string.IsNullOrWhiteSpace(_smtp.Username))
        {
            _logger.LogInformation(
                "[EMAIL MODE LOG] Kepada: {To} | Subjek: {Subject}\n{Body}", toEmail, subject, htmlBody);
            return;
        }

        // MODE KIRIM: kirim email sungguhan lewat SMTP
        using var message = new MailMessage
        {
            From = new MailAddress(_smtp.SenderEmail, _smtp.SenderName),
            Subject = subject,
            Body = htmlBody,
            IsBodyHtml = true
        };
        message.To.Add(toEmail);

        using var client = new SmtpClient(_smtp.Host, _smtp.Port)
        {
            EnableSsl = _smtp.EnableSsl,
            Credentials = new NetworkCredential(_smtp.Username, _smtp.Password)
        };

        await client.SendMailAsync(message);
    }
}