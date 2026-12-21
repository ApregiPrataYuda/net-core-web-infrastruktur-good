using System.ComponentModel.DataAnnotations;

namespace backendCoreNet.DTOs;

// Satu baris hak user pada satu submenu (respons)
public class UserAccessItemDto
{
    public int IdSubMenu { get; set; }
    public string SubMenuName { get; set; } = "";
    public int MenuId { get; set; }
    public string MenuName { get; set; } = "";
    public string Url { get; set; } = "";
    public bool CanView { get; set; }
    public bool CanCreate { get; set; }
    public bool CanUpdate { get; set; }
    public bool CanDelete { get; set; }
}

// Seluruh hak seorang user (respons)
public class UserAccessDto
{
    public int IdUser { get; set; }
    public string Username { get; set; } = "";
    public List<UserAccessItemDto> Items { get; set; } = new();
}

// Satu baris hak yang DITERIMA (request)
public class SaveAccessItemDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Id submenu tidak valid")]
    public int SubMenuId { get; set; }

    public bool CanView { get; set; }
    public bool CanCreate { get; set; }
    public bool CanUpdate { get; set; }
    public bool CanDelete { get; set; }
}

// Seluruh hak yang DITERIMA saat PUT
public class SaveUserAccessDto
{
    [Required(ErrorMessage = "Daftar hak wajib diisi")]
    public List<SaveAccessItemDto> Items { get; set; } = new();
}

// Empat hak tanpa id submenu: dipakai untuk PATCH satu submenu dan untuk "centang semua"
public class SaveAccessFlagsDto
{
    public bool CanView { get; set; }
    public bool CanCreate { get; set; }
    public bool CanUpdate { get; set; }
    public bool CanDelete { get; set; }
}


// Satu submenu di sidebar milik user, beserta haknya
public class MySubMenuDto
{
    public int IdSubMenu { get; set; }
    public string SubMenuName { get; set; } = "";
    public string Url { get; set; } = "";
    public bool CanView { get; set; }
    public bool CanCreate { get; set; }
    public bool CanUpdate { get; set; }
    public bool CanDelete { get; set; }
}

// Satu menu di sidebar milik user, berisi submenu yang boleh dilihat
public class MyMenuDto
{
    public int IdMenu { get; set; }
    public string MenuName { get; set; } = "";
    public string? Icon { get; set; }
    public List<MySubMenuDto> SubMenus { get; set; } = new();
}