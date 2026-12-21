namespace backendCoreNet.Helpers;

// Cermin dari bagian "Smtp" di konfigurasi
public class SmtpSettings
{
    public string Host { get; set; } = "";
    public int Port { get; set; } = 587;
    public string Username { get; set; } = "";       // Kosong = mode log (email tidak dikirim)
    public string Password { get; set; } = "";       // RAHASIA: simpan di User Secrets
    public string SenderEmail { get; set; } = "";
    public string SenderName { get; set; } = "backendCoreNet";
    public bool EnableSsl { get; set; } = true;
}