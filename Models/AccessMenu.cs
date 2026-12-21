using System.ComponentModel.DataAnnotations;

namespace backendCoreNet.Models;

// Menu mana yang boleh dilihat user (tabel ms_access_menu)
public class AccessMenu
{
    [Key]
    public int IdAccessMenu { get; set; }

    public int UserId { get; set; }
    public User? User { get; set; }

    public int MenuId { get; set; }
    public Menu? Menu { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}