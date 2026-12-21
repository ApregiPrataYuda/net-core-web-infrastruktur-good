using System.ComponentModel.DataAnnotations;

namespace backendCoreNet.DTOs;

// Bentuk data SubMenu yang DIKIRIM ke client (respons)
public class SubMenuDto
{
    public int IdSubMenu { get; set; }
    public int MenuId { get; set; }
    public string MenuName { get; set; } = "";        // Nama menu induk (supaya client tidak perlu query lagi)
    public string SubMenuName { get; set; } = "";
    public string Url { get; set; } = "";
    public int Urutan { get; set; }
    public bool IsActive { get; set; }
}

// Bentuk data yang DITERIMA saat membuat DAN mengubah SubMenu (POST dan PUT)
public class SaveSubMenuDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Menu induk wajib dipilih")]
    public int MenuId { get; set; }

    [Required(ErrorMessage = "Nama submenu wajib diisi")]
    [StringLength(100, ErrorMessage = "Nama submenu maksimal 100 karakter")]
    public string SubMenuName { get; set; } = "";

    [Required(ErrorMessage = "Url wajib diisi")]
    [StringLength(200, ErrorMessage = "Url maksimal 200 karakter")]
    [RegularExpression(@"^/\S*$", ErrorMessage = "Url harus diawali '/' dan tanpa spasi")]
    public string Url { get; set; } = "";

    [Range(0, 9999, ErrorMessage = "Urutan harus antara 0 dan 9999")]
    public int Urutan { get; set; }

    public bool IsActive { get; set; } = true;
}