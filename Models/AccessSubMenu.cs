using System.ComponentModel.DataAnnotations;

namespace backendCoreNet.Models;

// Hak user di satu halaman (tabel ms_access_submenu)
public class AccessSubMenu
{
    [Key]
    public int IdAccessSubMenu { get; set; }

    public int UserId { get; set; }
    public User? User { get; set; }

    public int SubMenuId { get; set; }
    public SubMenu? SubMenu { get; set; }

    // Empat hak dasar (CRUD)
    public bool CanView { get; set; }                 // GET
    public bool CanCreate { get; set; }               // POST
    public bool CanUpdate { get; set; }               // PUT
    public bool CanDelete { get; set; }               // DELETE

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}