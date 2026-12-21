using System.ComponentModel.DataAnnotations;

namespace backendCoreNet.Models;

// Satu objek = satu permintaan reset password (tabel ms_password_reset_tokens)
public class PasswordResetToken
{
    [Key]
    public int IdPasswordResetToken { get; set; }

    public int UserId { get; set; }                  // Pemilik token
    public User? User { get; set; }                  // Navigation property

    public string TokenHash { get; set; } = "";      // SHA-256 dari token asli (token asli hanya ada di email)
    public DateTime ExpiresAt { get; set; }          // Batas berlaku (pendek, misalnya 30 menit)
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UsedAt { get; set; }            // Terisi saat token dipakai: sekali pakai

    // Token masih sah kalau belum dipakai dan belum kedaluwarsa
    public bool IsActive => UsedAt == null && ExpiresAt > DateTime.UtcNow;
}