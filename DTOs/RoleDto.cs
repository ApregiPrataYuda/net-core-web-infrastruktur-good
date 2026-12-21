using System.ComponentModel.DataAnnotations;

namespace backendCoreNet.DTOs;

// Bentuk data Role yang DIKIRIM ke client (respons)
public class RoleDto
{
    public int IdRole { get; set; }
    public string KodeRole { get; set; } = "";
    public string RoleName { get; set; } = "";
    public string? Description { get; set; }
}

// Bentuk data yang DITERIMA saat membuat Role baru (request body POST)
public class CreateRoleDto
{
    [Required(ErrorMessage = "Kode role wajib diisi")]
    [StringLength(20, ErrorMessage = "Kode role maksimal 20 karakter")]
    public string KodeRole { get; set; } = "";

    [Required(ErrorMessage = "Nama role wajib diisi")]
    [StringLength(100, ErrorMessage = "Nama role maksimal 100 karakter")]
    public string RoleName { get; set; } = "";

    [StringLength(255, ErrorMessage = "Deskripsi maksimal 255 karakter")]
    public string? Description { get; set; }
}

// Bentuk data yang DITERIMA saat mengubah Role (request body PUT)
// KodeRole tidak ada di sini: kode tidak boleh diubah setelah dibuat
public class UpdateRoleDto
{
    [Required(ErrorMessage = "Nama role wajib diisi")]
    [StringLength(100, ErrorMessage = "Nama role maksimal 100 karakter")]
    public string RoleName { get; set; } = "";

    [StringLength(255, ErrorMessage = "Deskripsi maksimal 255 karakter")]
    public string? Description { get; set; }
}