namespace backendCoreNet.Helpers;

// Cermin dari bagian "PasswordReset" di konfigurasi
public class PasswordResetSettings
{
    public int TokenExpiryMinutes { get; set; } = 30;                                   // Umur token reset
    public string FrontendResetUrl { get; set; } = "http://localhost:5173/reset-password";  // Halaman reset di frontend
}