namespace backendCoreNet.Services;

public interface IEmailService
{
    Task SendAsync(string toEmail, string subject, string htmlBody);   // Kirim satu email
}