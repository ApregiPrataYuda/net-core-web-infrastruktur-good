using System.ComponentModel.DataAnnotations;

namespace backendCoreNet.DTOs;

// Data user yang DIKIRIM ke client (tanpa password)
public class UserDto
{
    public int IdUser { get; set; }
    public string Fullname { get; set; } = "";
    public string Username { get; set; } = "";
    public string Email { get; set; } = "";
    public string? Image { get; set; }
    public int RoleId { get; set; }
    public string RoleCode { get; set; } = "";
    public string RoleName { get; set; } = "";
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

// Data yang DITERIMA saat admin membuat user
public class CreateUserDto
{
    [Required(ErrorMessage = "Nama lengkap wajib diisi")]
    [StringLength(100, ErrorMessage = "Nama lengkap maksimal 100 karakter")]
    public string Fullname { get; set; } = "";

    [Required(ErrorMessage = "Username wajib diisi")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Username 3 sampai 50 karakter")]
    public string Username { get; set; } = "";

    [Required(ErrorMessage = "Email wajib diisi")]
    [EmailAddress(ErrorMessage = "Format email tidak valid")]
    [StringLength(100, ErrorMessage = "Email maksimal 100 karakter")]
    public string Email { get; set; } = "";

    // Samakan aturan panjangnya dengan RegisterDto milikmu
    [Required(ErrorMessage = "Password wajib diisi")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Password minimal 6 karakter")]
    public string Password { get; set; } = "";

    [Range(1, int.MaxValue, ErrorMessage = "Role wajib dipilih")]
    public int RoleId { get; set; }
}

// Data yang DITERIMA saat admin mengubah user (tanpa password)
public class UpdateUserDto
{
    [Required(ErrorMessage = "Nama lengkap wajib diisi")]
    [StringLength(100, ErrorMessage = "Nama lengkap maksimal 100 karakter")]
    public string Fullname { get; set; } = "";

    [Required(ErrorMessage = "Username wajib diisi")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Username 3 sampai 50 karakter")]
    public string Username { get; set; } = "";

    [Required(ErrorMessage = "Email wajib diisi")]
    [EmailAddress(ErrorMessage = "Format email tidak valid")]
    [StringLength(100, ErrorMessage = "Email maksimal 100 karakter")]
    public string Email { get; set; } = "";

    [Range(1, int.MaxValue, ErrorMessage = "Role wajib dipilih")]
    public int RoleId { get; set; }

    public bool IsActive { get; set; } = true;
}