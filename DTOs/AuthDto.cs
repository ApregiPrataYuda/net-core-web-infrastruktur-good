using System.ComponentModel.DataAnnotations;

namespace backendCoreNet.DTOs;

// Data yang DITERIMA saat register
public class RegisterDto
{
    [Required(ErrorMessage = "Nama lengkap wajib diisi")]
    [StringLength(100, ErrorMessage = "Nama lengkap maksimal 100 karakter")]
    public string Fullname { get; set; } = "";

    [Required(ErrorMessage = "Username wajib diisi")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Username 3 sampai 50 karakter")]
    public string Username { get; set; } = "";

    [Required(ErrorMessage = "Email wajib diisi")]
    [EmailAddress(ErrorMessage = "Format email tidak valid")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Password wajib diisi")]
    [MinLength(8, ErrorMessage = "Password minimal 8 karakter")]
    public string Password { get; set; } = "";
}

// Data yang DITERIMA saat login
public class LoginDto
{
    [Required(ErrorMessage = "Username atau email wajib diisi")]
    public string Username { get; set; } = "";   // Boleh berisi username ATAU email

    [Required(ErrorMessage = "Password wajib diisi")]
    public string Password { get; set; } = "";
}

// Data yang DIKIRIM balik setelah login atau refresh berhasil
public class AuthResponseDto
{
    public string AccessToken { get; set; } = "";         // Token JWT (berumur pendek)
    public DateTime ExpiresAt { get; set; }               // Kapan access token kedaluwarsa (UTC)
    public string RefreshToken { get; set; } = "";        // Token pembaruan (berumur panjang)
    public DateTime RefreshTokenExpiresAt { get; set; }   // Kapan refresh token kedaluwarsa (UTC)
    public UserInfoDto User { get; set; } = new();
}

// Data yang DITERIMA saat refresh token dan logout
public class RefreshTokenRequestDto
{
    [Required(ErrorMessage = "Refresh token wajib diisi")]
    public string RefreshToken { get; set; } = "";
}

// Data yang DITERIMA saat ubah password (user sudah login)
public class ChangePasswordDto
{
    [Required(ErrorMessage = "Password saat ini wajib diisi")]
    public string CurrentPassword { get; set; } = "";

    [Required(ErrorMessage = "Password baru wajib diisi")]
    [MinLength(8, ErrorMessage = "Password baru minimal 8 karakter")]
    public string NewPassword { get; set; } = "";

    [Required(ErrorMessage = "Konfirmasi password wajib diisi")]
    [Compare(nameof(NewPassword), ErrorMessage = "Konfirmasi password tidak sama dengan password baru")]
    public string ConfirmNewPassword { get; set; } = "";
}

// Ringkasan user yang aman ditampilkan (TANPA password)
public class UserInfoDto
{
    public int IdUser { get; set; }
    public string Fullname { get; set; } = "";
    public string Username { get; set; } = "";
    public string Email { get; set; } = "";
    public string RoleCode { get; set; } = "";
}

// Data yang DITERIMA saat lupa password
public class ForgotPasswordDto
{
    [Required(ErrorMessage = "Email wajib diisi")]
    [EmailAddress(ErrorMessage = "Format email tidak valid")]
    public string Email { get; set; } = "";
}

// Data yang DITERIMA saat reset password (token datang dari email)
public class ResetPasswordDto
{
    [Required(ErrorMessage = "Token wajib diisi")]
    public string Token { get; set; } = "";

    [Required(ErrorMessage = "Password baru wajib diisi")]
    [MinLength(8, ErrorMessage = "Password baru minimal 8 karakter")]
    public string NewPassword { get; set; } = "";

    [Required(ErrorMessage = "Konfirmasi password wajib diisi")]
    [Compare(nameof(NewPassword), ErrorMessage = "Konfirmasi password tidak sama dengan password baru")]
    public string ConfirmNewPassword { get; set; } = "";
}