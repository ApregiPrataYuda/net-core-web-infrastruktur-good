using System.ComponentModel.DataAnnotations;
namespace backendCoreNet.Models;  //ini harus sama dengan nama folder tempat file ini berada, agar bisa diakses dari file lain

// Satu objek Role = satu baris di tabel ms_role
public class Role
{
     [Key]
    public int IdRole { get; set; }               // Primary key (otomatis naik)
    public string KodeRole { get; set; } = "";       // Kode unik, contoh: "ADMIN", "GUEST"
    public string RoleName { get; set; } = "";       // Nama tampil, contoh: "Administrator"
    public string? Description { get; set; }         // Keterangan (boleh kosong)
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;  // Waktu dibuat
    public DateTime? DeletedAt { get; set; }         // Soft delete: null = aktif, terisi = dianggap terhapus
}