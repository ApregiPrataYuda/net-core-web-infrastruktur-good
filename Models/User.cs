using System.ComponentModel.DataAnnotations;

namespace backendCoreNet.Models;

// Satu objek User = satu baris di tabel ms_users
public class User
{
    [Key]                                              // Tandai sebagai primary key (nama IdUser tidak otomatis dikenali)
    public int IdUser { get; set; }                    // -> kolom id_user

    public string Fullname { get; set; } = "";         // -> fullname
    public string Username { get; set; } = "";         // -> username (unik)
    public string Email { get; set; } = "";            // -> email (unik)

    // Verifikasi email
    public DateTime? EmailVerifiedAt { get; set; }               // null = belum terverifikasi
    public string? EmailVerificationToken { get; set; }          // token yang dikirim lewat email
    public DateTime? EmailVerificationExpiresAt { get; set; }    // batas berlaku token

    public string Password { get; set; } = "";         // Isinya HASH BCrypt, bukan password asli
    public string? Image { get; set; }                 // Path atau nama file foto profil (boleh kosong)

    public int RoleId { get; set; }                    // Foreign key -> role_id
    public Role? Role { get; set; }                    // Navigation property ke tabel role

    public int? GroupId { get; set; }                  // -> group_id (belum ada tabelnya, kolom biasa)
    public int? DivisiId { get; set; }                 // -> divisi_id (belum ada tabelnya, kolom biasa)

    public bool IsActive { get; set; } = true;         // false = akun dinonaktifkan
    public string? RememberToken { get; set; }         // -> remember_token

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }           // Diisi saat data diubah
    public DateTime? DeletedAt { get; set; }           // Soft delete: null = aktif
}