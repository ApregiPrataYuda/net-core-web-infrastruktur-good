using System.ComponentModel.DataAnnotations;

namespace backendCoreNet.Models;

// Menu utama (tabel ms_menu), contoh: "Master Data"
public class Menu
{
    [Key]
    public int IdMenu { get; set; }

    public string MenuName { get; set; } = "";
    public string? Icon { get; set; }                 // Nama ikon untuk frontend (boleh kosong)
    public int Urutan { get; set; }                   // Urutan tampil
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }          // Soft delete

    public List<SubMenu> SubMenus { get; set; } = new();   // Satu menu punya banyak submenu
}