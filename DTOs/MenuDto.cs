using System.ComponentModel.DataAnnotations;

namespace backendCoreNet.DTOs;

// Bentuk data Menu yang DIKIRIM ke client (respons)
public class MenuDto
{
    public int IdMenu { get; set; }
    public string MenuName { get; set; } = "";
    public string? Icon { get; set; }
    public int Urutan { get; set; }
    public bool IsActive { get; set; }
}

// Bentuk data yang DITERIMA saat membuat DAN mengubah Menu (POST dan PUT)
public class SaveMenuDto
{
    [Required(ErrorMessage = "Nama menu wajib diisi")]
    [StringLength(100, ErrorMessage = "Nama menu maksimal 100 karakter")]
    public string MenuName { get; set; } = "";

    [StringLength(50, ErrorMessage = "Ikon maksimal 50 karakter")]
    public string? Icon { get; set; }

    [Range(0, 9999, ErrorMessage = "Urutan harus antara 0 dan 9999")]
    public int Urutan { get; set; }

    public bool IsActive { get; set; } = true;
}

// BARU: satu menu beserta submenu-nya (untuk sidebar)
public class MenuTreeDto
{
    public int IdMenu { get; set; }
    public string MenuName { get; set; } = "";
    public string? Icon { get; set; }
    public int Urutan { get; set; }
    public List<SubMenuItemDto> SubMenus { get; set; } = new();
}

// BARU: ringkasan submenu di dalam menu
public class SubMenuItemDto
{
    public int IdSubMenu { get; set; }
    public string SubMenuName { get; set; } = "";
    public string Url { get; set; } = "";
    public int Urutan { get; set; }
}