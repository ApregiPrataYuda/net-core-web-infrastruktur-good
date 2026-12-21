namespace backendCoreNet.Helpers;

// Cermin dari bagian "Jwt" di konfigurasi (appsettings.json + User Secrets)
public class JwtSettings
{
    public string Key { get; set; } = "";                 // RAHASIA: datang dari User Secrets
    public string Issuer { get; set; } = "";              // Siapa penerbit token
    public string Audience { get; set; } = "";            // Untuk siapa token ditujukan
    public int ExpiryMinutes { get; set; } = 60;          // Masa berlaku access token (menit)
    public int RefreshTokenExpiryDays { get; set; } = 7;  // BARU: masa berlaku refresh token (hari)
}