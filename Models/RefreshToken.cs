using System.ComponentModel.DataAnnotations;

namespace backendCoreNet.Models;

// Satu objek = satu refresh token milik satu user (tabel ms_refresh_tokens)
public class RefreshToken
{
    [Key]
    public int IdRefreshToken { get; set; }

    public int UserId { get; set; }                  // Foreign key ke user pemilik token
    public User? User { get; set; }                  // Navigation property

    public string Token { get; set; } = "";          // String acak panjang yang dikirim ke client
    public DateTime ExpiresAt { get; set; }          // Batas berlaku (misalnya 7 hari)
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsRevoked { get; set; }              // true = sudah dicabut (logout atau sudah dipakai)
    public DateTime? RevokedAt { get; set; }         // Kapan dicabut

    // Token masih sah kalau belum dicabut dan belum kedaluwarsa
    public bool IsActive => !IsRevoked && ExpiresAt > DateTime.UtcNow;
}