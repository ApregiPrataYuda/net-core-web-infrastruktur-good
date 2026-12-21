using backendCoreNet.Data;
using backendCoreNet.DTOs;
using backendCoreNet.Helpers;
using backendCoreNet.Models;
using Microsoft.EntityFrameworkCore;

namespace backendCoreNet.Services;

public class SubMenuService : ISubMenuService
{
    private readonly AppDbContext _db;   // Disuntik oleh DI

    public SubMenuService(AppDbContext db)
    {
        _db = db;
    }

    // Ambil submenu aktif; bisa disaring per menu dan dicari lewat nama atau url
    public async Task<PagedResult<SubMenuDto>> GetAllAsync(int page, int pageSize, string? search, int? menuId)
    {
        var query = _db.SubMenus.Where(s => s.DeletedAt == null);

        if (menuId.HasValue)
            query = query.Where(s => s.MenuId == menuId.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search.Trim()}%";
            query = query.Where(s =>
                EF.Functions.ILike(s.SubMenuName, pattern) ||
                EF.Functions.ILike(s.Url, pattern));
        }

        return await query
            .OrderBy(s => s.Menu!.Urutan).ThenBy(s => s.Urutan).ThenBy(s => s.IdSubMenu)
            .Select(s => new SubMenuDto
            {
                IdSubMenu = s.IdSubMenu,
                MenuId = s.MenuId,
                MenuName = s.Menu!.MenuName,          // Diterjemahkan menjadi JOIN di SQL
                SubMenuName = s.SubMenuName,
                Url = s.Url,
                Urutan = s.Urutan,
                IsActive = s.IsActive
            })
            .ToPagedResultAsync(page, pageSize);
    }

    public async Task<SubMenuDto> GetByIdAsync(int id)
    {
        var sub = await FindActiveAsync(id);
        return ToDto(sub, sub.Menu?.MenuName ?? "");
    }

    public async Task<SubMenuDto> CreateAsync(SaveSubMenuDto dto)
    {
        var menu = await FindActiveMenuAsync(dto.MenuId);      // Menu induk harus ada
        var url = NormalizeUrl(dto.Url);

        // Cek kembar SEMUA baris (termasuk yang di-soft-delete) karena index unik tetap menghitungnya
        if (await _db.SubMenus.AnyAsync(s => s.Url == url))
            throw new DuplicateDataException($"Url '{url}' sudah dipakai submenu lain.");

        var sub = new SubMenu
        {
            MenuId = menu.IdMenu,
            SubMenuName = dto.SubMenuName.Trim(),
            Url = url,
            Urutan = dto.Urutan,
            IsActive = dto.IsActive
        };

        _db.SubMenus.Add(sub);
        await _db.SaveChangesAsync();
        return ToDto(sub, menu.MenuName);
    }

    public async Task<SubMenuDto> UpdateAsync(int id, SaveSubMenuDto dto)
    {
        var sub = await FindActiveAsync(id);
        var menu = await FindActiveMenuAsync(dto.MenuId);      // Menu tujuan harus ada
        var url = NormalizeUrl(dto.Url);

        // Cek kembar, abaikan submenu yang sedang diubah itu sendiri
        if (await _db.SubMenus.AnyAsync(s => s.IdSubMenu != id && s.Url == url))
            throw new DuplicateDataException($"Url '{url}' sudah dipakai submenu lain.");

        sub.MenuId = menu.IdMenu;
        sub.SubMenuName = dto.SubMenuName.Trim();
        sub.Url = url;
        sub.Urutan = dto.Urutan;
        sub.IsActive = dto.IsActive;
        sub.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return ToDto(sub, menu.MenuName);
    }

    // Soft delete: ditolak kalau submenu masih dipakai oleh hak akses user
    public async Task DeleteAsync(int id)
    {
        var sub = await FindActiveAsync(id);

        var dipakai = await _db.AccessSubMenus.AnyAsync(a => a.SubMenuId == id);
        if (dipakai)
            throw new ValidationException("Submenu masih dipakai oleh hak akses user, hapus hak aksesnya dulu.");

        sub.DeletedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }

    // ---------- Helper privat ----------

    // Cari submenu aktif beserta menu induknya
    private async Task<SubMenu> FindActiveAsync(int id)
    {
        var sub = await _db.SubMenus.Include(s => s.Menu)
            .FirstOrDefaultAsync(s => s.IdSubMenu == id && s.DeletedAt == null);
        if (sub == null)
            throw new ValidationException("Submenu tidak ditemukan.");
        return sub;
    }

    // Cari menu aktif untuk dijadikan induk
    private async Task<Menu> FindActiveMenuAsync(int menuId)
    {
        var menu = await _db.Menus.FirstOrDefaultAsync(m => m.IdMenu == menuId && m.DeletedAt == null);
        if (menu == null)
            throw new ValidationException("Menu induk tidak ditemukan.");
        return menu;
    }

    // Url disimpan huruf kecil dan tanpa spasi, supaya "/API/Roles" dan "/api/roles" tidak dianggap berbeda
    private static string NormalizeUrl(string url) => url.Trim().ToLower();

    private static SubMenuDto ToDto(SubMenu s, string menuName) => new()
    {
        IdSubMenu = s.IdSubMenu,
        MenuId = s.MenuId,
        MenuName = menuName,
        SubMenuName = s.SubMenuName,
        Url = s.Url,
        Urutan = s.Urutan,
        IsActive = s.IsActive
    };
}