using System.ComponentModel.DataAnnotations;

namespace backendCoreNet.Models;

// Halaman di dalam menu (tabel ms_submenu), contoh: "Roles" dengan Url "/api/Roles"
public class SubMenu
{
    [Key]
    public int IdSubMenu { get; set; }

    public int MenuId { get; set; }                   // Foreign key ke menu induk
    public Menu? Menu { get; set; }

    public string SubMenuName { get; set; } = "";
    public string Url { get; set; } = "";             // Dipakai untuk mencocokkan hak akses
    public int Urutan { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
}