using backendCoreNet.Models;
using Microsoft.EntityFrameworkCore;

namespace backendCoreNet.Data;

public class AppDbContext : DbContext
{
    // Options (connection string dll) dikirim lewat DI dari Program.cs
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Satu DbSet = satu tabel yang bisa di-query
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<PasswordResetToken> PasswordResetTokens => Set<PasswordResetToken>();
    public DbSet<Menu> Menus => Set<Menu>();
    public DbSet<SubMenu> SubMenus => Set<SubMenu>();
    public DbSet<AccessMenu> AccessMenus => Set<AccessMenu>();
    public DbSet<AccessSubMenu> AccessSubMenus => Set<AccessSubMenu>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Role>(e =>
        {
            e.ToTable("ms_role");
            e.HasIndex(x => x.KodeRole).IsUnique();       // Kode role tidak boleh kembar
        });

        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("ms_users");
            e.HasIndex(x => x.Username).IsUnique();
            e.HasIndex(x => x.Email).IsUnique();

            // Relasi: satu Role punya banyak User
            e.HasOne(x => x.Role)
             .WithMany()
             .HasForeignKey(x => x.RoleId)
             .OnDelete(DeleteBehavior.Restrict);          // Role yang masih dipakai tidak bisa dihapus
        });

        modelBuilder.Entity<RefreshToken>(e =>
        {
            e.ToTable("ms_refresh_tokens");
            e.HasIndex(x => x.Token).IsUnique();

            e.HasOne(x => x.User)
             .WithMany()
             .HasForeignKey(x => x.UserId)
             .OnDelete(DeleteBehavior.Cascade);           // User dihapus permanen -> token ikut terhapus
        });

        modelBuilder.Entity<PasswordResetToken>(e =>
        {
            e.ToTable("ms_password_reset_tokens");
            e.HasIndex(x => x.TokenHash).IsUnique();

            e.HasOne(x => x.User)
             .WithMany()
             .HasForeignKey(x => x.UserId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // ---------- Menu dan hak akses ----------

        modelBuilder.Entity<Menu>(e =>
        {
            e.ToTable("ms_menu");
        });

        modelBuilder.Entity<SubMenu>(e =>
        {
            e.ToTable("ms_submenu");
            e.HasIndex(x => x.Url).IsUnique();            // Satu Url = satu submenu (dipakai untuk mencocokkan hak)

            // Relasi: satu Menu punya banyak SubMenu
            e.HasOne(x => x.Menu)
             .WithMany(m => m.SubMenus)
             .HasForeignKey(x => x.MenuId)
             .OnDelete(DeleteBehavior.Restrict);          // Menu yang masih punya submenu tidak bisa dihapus
        });

        modelBuilder.Entity<AccessMenu>(e =>
        {
            e.ToTable("ms_access_menu");
            e.HasIndex(x => new { x.UserId, x.MenuId }).IsUnique();   // Satu user, satu menu: satu baris

            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId)
             .OnDelete(DeleteBehavior.Cascade);           // User dihapus -> haknya ikut terhapus
            e.HasOne(x => x.Menu).WithMany().HasForeignKey(x => x.MenuId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AccessSubMenu>(e =>
        {
            e.ToTable("ms_access_submenu");
            e.HasIndex(x => new { x.UserId, x.SubMenuId }).IsUnique();   // Satu user, satu submenu: satu baris

            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.SubMenu).WithMany().HasForeignKey(x => x.SubMenuId)
             .OnDelete(DeleteBehavior.Restrict);
        });
    }
}