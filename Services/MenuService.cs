using backendCoreNet.Data;
using backendCoreNet.DTOs;
using backendCoreNet.Helpers;
using backendCoreNet.Models;
using Microsoft.EntityFrameworkCore;

namespace backendCoreNet.Services;

public class MenuService : IMenuService
{
    private readonly AppDbContext _db;   // Disuntik oleh DI

    public MenuService(AppDbContext db)
    {
        _db = db;
    }

    // Ambil menu aktif dengan pagination dan pencarian opsional
    public async Task<PagedResult<MenuDto>> GetAllAsync(int page, int pageSize, string? search)
    {
        var query = _db.Menus.Where(m => m.DeletedAt == null);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search.Trim()}%";
            query = query.Where(m => EF.Functions.ILike(m.MenuName, pattern));
        }

        return await query
            .OrderBy(m => m.Urutan).ThenBy(m => m.IdMenu)    // Urut sesuai Urutan, lalu id
            .Select(m => new MenuDto
            {
                IdMenu = m.IdMenu,
                MenuName = m.MenuName,
                Icon = m.Icon,
                Urutan = m.Urutan,
                IsActive = m.IsActive
            })
            .ToPagedResultAsync(page, pageSize);
    }

    // Menu + submenu yang aktif, tanpa pagination (untuk sidebar)
    public async Task<List<MenuTreeDto>> GetTreeAsync()
    {
        return await _db.Menus
            .Where(m => m.DeletedAt == null && m.IsActive)
            .OrderBy(m => m.Urutan).ThenBy(m => m.IdMenu)
            .Select(m => new MenuTreeDto
            {
                IdMenu = m.IdMenu,
                MenuName = m.MenuName,
                Icon = m.Icon,
                Urutan = m.Urutan,
                // Submenu ikut diambil dalam query yang sama; hanya yang aktif dan belum dihapus
                SubMenus = m.SubMenus
                    .Where(s => s.DeletedAt == null && s.IsActive)
                    .OrderBy(s => s.Urutan).ThenBy(s => s.IdSubMenu)
                    .Select(s => new SubMenuItemDto
                    {
                        IdSubMenu = s.IdSubMenu,
                        SubMenuName = s.SubMenuName,
                        Url = s.Url,
                        Urutan = s.Urutan
                    })
                    .ToList()
            })
            .ToListAsync();
    }

    public async Task<MenuDto> GetByIdAsync(int id)
    {
        var menu = await FindActiveAsync(id);
        return ToDto(menu);
    }

    public async Task<MenuDto> CreateAsync(SaveMenuDto dto)
    {
        var name = dto.MenuName.Trim();

        // Nama menu tidak boleh kembar di antara menu aktif (tidak peka huruf besar-kecil)
        if (await _db.Menus.AnyAsync(m => m.DeletedAt == null && m.MenuName.ToLower() == name.ToLower()))
            throw new DuplicateDataException($"Menu '{name}' sudah ada.");

        var menu = new Menu
        {
            MenuName = name,
            Icon = dto.Icon?.Trim(),
            Urutan = dto.Urutan,
            IsActive = dto.IsActive
        };

        _db.Menus.Add(menu);
        await _db.SaveChangesAsync();
        return ToDto(menu);
    }

    public async Task<MenuDto> UpdateAsync(int id, SaveMenuDto dto)
    {
        var menu = await FindActiveAsync(id);
        var name = dto.MenuName.Trim();

        // Cek kembar, tetapi abaikan menu yang sedang diubah itu sendiri
        if (await _db.Menus.AnyAsync(m => m.IdMenu != id && m.DeletedAt == null
                                          && m.MenuName.ToLower() == name.ToLower()))
            throw new DuplicateDataException($"Menu '{name}' sudah ada.");

        menu.MenuName = name;
        menu.Icon = dto.Icon?.Trim();
        menu.Urutan = dto.Urutan;
        menu.IsActive = dto.IsActive;
        menu.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return ToDto(menu);
    }

    // Soft delete: ditolak kalau menu masih punya submenu aktif
    public async Task DeleteAsync(int id)
    {
        var menu = await FindActiveAsync(id);

        var punyaSubMenu = await _db.SubMenus.AnyAsync(s => s.MenuId == id && s.DeletedAt == null);
        if (punyaSubMenu)
            throw new ValidationException("Menu masih memiliki submenu, hapus submenunya dulu.");

        menu.DeletedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }

    // ---------- Helper privat ----------

    private async Task<Menu> FindActiveAsync(int id)
    {
        var menu = await _db.Menus.FirstOrDefaultAsync(m => m.IdMenu == id && m.DeletedAt == null);
        if (menu == null)
            throw new ValidationException("Menu tidak ditemukan.");
        return menu;
    }

    private static MenuDto ToDto(Menu m) => new()
    {
        IdMenu = m.IdMenu,
        MenuName = m.MenuName,
        Icon = m.Icon,
        Urutan = m.Urutan,
        IsActive = m.IsActive
    };
}