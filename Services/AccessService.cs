using backendCoreNet.Data;
using backendCoreNet.DTOs;
using backendCoreNet.Helpers;
using backendCoreNet.Models;
using Microsoft.EntityFrameworkCore;

namespace backendCoreNet.Services;

public class AccessService : IAccessService
{
    private readonly AppDbContext _db;   // Disuntik oleh DI

    public AccessService(AppDbContext db)
    {
        _db = db;
    }

    // ---------- LIHAT HAK USER ----------
    // Menampilkan SEMUA submenu aktif; yang belum diberi hak tampil dengan semua hak false
    public async Task<UserAccessDto> GetUserAccessAsync(int userId)
    {
        var user = await FindActiveUserAsync(userId);

        var granted = await _db.AccessSubMenus
            .Where(a => a.UserId == userId)
            .ToDictionaryAsync(a => a.SubMenuId);

        var subs = await _db.SubMenus
            .Where(s => s.DeletedAt == null && s.IsActive && s.Menu!.DeletedAt == null && s.Menu!.IsActive)
            .OrderBy(s => s.Menu!.Urutan).ThenBy(s => s.Menu!.IdMenu)
            .ThenBy(s => s.Urutan).ThenBy(s => s.IdSubMenu)
            .Select(s => new
            {
                s.IdSubMenu,
                s.SubMenuName,
                s.MenuId,
                MenuName = s.Menu!.MenuName,
                s.Url
            })
            .ToListAsync();

        var items = subs.Select(s =>
        {
            granted.TryGetValue(s.IdSubMenu, out var a);   // a = null kalau belum pernah diberi hak
            return new UserAccessItemDto
            {
                IdSubMenu = s.IdSubMenu,
                SubMenuName = s.SubMenuName,
                MenuId = s.MenuId,
                MenuName = s.MenuName,
                Url = s.Url,
                CanView = a?.CanView ?? false,
                CanCreate = a?.CanCreate ?? false,
                CanUpdate = a?.CanUpdate ?? false,
                CanDelete = a?.CanDelete ?? false
            };
        }).ToList();

        return new UserAccessDto { IdUser = user.IdUser, Username = user.Username, Items = items };
    }

    // ---------- TIMPA SEMUA HAK (PUT user/{id}) ----------
    public async Task<UserAccessDto> SetUserAccessAsync(int userId, SaveUserAccessDto dto)
    {
        await FindActiveUserAsync(userId);
        await ApplyAsync(userId, dto.Items, replaceAll: true);
        return await GetUserAccessAsync(userId);
    }

    // ---------- UBAH SATU SUBMENU (PATCH user/{id}/submenu/{subMenuId}) ----------
    public async Task<UserAccessDto> SetSubMenuAccessAsync(int userId, int subMenuId, SaveAccessFlagsDto dto)
    {
        await FindActiveUserAsync(userId);

        var item = new SaveAccessItemDto
        {
            SubMenuId = subMenuId,
            CanView = dto.CanView,
            CanCreate = dto.CanCreate,
            CanUpdate = dto.CanUpdate,
            CanDelete = dto.CanDelete
        };

        // replaceAll: false -> submenu lain TIDAK disentuh
        await ApplyAsync(userId, new List<SaveAccessItemDto> { item }, replaceAll: false);
        return await GetUserAccessAsync(userId);
    }

    // ---------- CENTANG SEMUA (PUT user/{id}/all?menuId=) ----------
    // Semua true = centang semua, semua false = cabut semua
    public async Task<UserAccessDto> SetAllAccessAsync(int userId, SaveAccessFlagsDto dto, int? menuId)
    {
        await FindActiveUserAsync(userId);

        var query = _db.SubMenus
            .Where(s => s.DeletedAt == null && s.IsActive && s.Menu!.DeletedAt == null && s.Menu!.IsActive);

        if (menuId.HasValue)
            query = query.Where(s => s.MenuId == menuId.Value);   // Hanya satu grup menu

        var subMenuIds = await query.Select(s => s.IdSubMenu).ToListAsync();

        if (menuId.HasValue && subMenuIds.Count == 0)
            throw new ValidationException("Menu tidak ditemukan atau tidak punya submenu aktif.");

        var items = subMenuIds.Select(id => new SaveAccessItemDto
        {
            SubMenuId = id,
            CanView = dto.CanView,
            CanCreate = dto.CanCreate,
            CanUpdate = dto.CanUpdate,
            CanDelete = dto.CanDelete
        }).ToList();

        // Tanpa menuId = seluruh submenu (timpa total); dengan menuId = hanya grup itu
        await ApplyAsync(userId, items, replaceAll: !menuId.HasValue);
        return await GetUserAccessAsync(userId);
    }

    // ---------- Fungsi inti: dipakai oleh semua operasi di atas ----------
    // replaceAll = true  : baris hak user yang TIDAK ada di items ikut dihapus
    // replaceAll = false : hanya submenu di items yang diubah
    private async Task ApplyAsync(int userId, List<SaveAccessItemDto> items, bool replaceAll)
    {
        // Validasi: tidak boleh ada submenu ganda
        var ids = items.Select(i => i.SubMenuId).ToList();
        if (ids.Count != ids.Distinct().Count())
            throw new ValidationException("Ada submenu yang dikirim lebih dari sekali.");

        // Validasi: hak tambah/ubah/hapus mensyaratkan hak lihat
        foreach (var i in items)
        {
            if ((i.CanCreate || i.CanUpdate || i.CanDelete) && !i.CanView)
                throw new ValidationException("Hak tambah, ubah, atau hapus mensyaratkan hak lihat (canView).");
        }

        // Validasi: semua submenu harus ada dan aktif
        var subs = await _db.SubMenus
            .Where(s => ids.Contains(s.IdSubMenu) && s.DeletedAt == null && s.IsActive
                        && s.Menu!.DeletedAt == null && s.Menu!.IsActive)
            .ToListAsync();
        if (subs.Count != ids.Count)
            throw new ValidationException("Ada submenu yang tidak ditemukan atau tidak aktif.");

        var existing = await _db.AccessSubMenus.Where(a => a.UserId == userId).ToListAsync();
        var itemIds = ids.ToHashSet();

        // Himpunan submenu yang AKAN punya hak lihat setelah perubahan (untuk menghitung ms_access_menu)
        var finalViewIds = existing.Select(a => a.SubMenuId).ToHashSet();

        // Mode timpa: hapus hak yang tidak disebut sama sekali
        if (replaceAll)
        {
            var toRemove = existing.Where(a => !itemIds.Contains(a.SubMenuId)).ToList();
            _db.AccessSubMenus.RemoveRange(toRemove);
            foreach (var r in toRemove) finalViewIds.Remove(r.SubMenuId);
        }

        foreach (var item in items)
        {
            var row = existing.FirstOrDefault(a => a.SubMenuId == item.SubMenuId);

            if (!item.CanView)
            {
                // Tanpa hak lihat = tidak punya hak sama sekali -> hapus barisnya
                if (row != null) _db.AccessSubMenus.Remove(row);
                finalViewIds.Remove(item.SubMenuId);
                continue;
            }

            if (row == null)
            {
                _db.AccessSubMenus.Add(new AccessSubMenu
                {
                    UserId = userId,
                    SubMenuId = item.SubMenuId,
                    CanView = item.CanView,
                    CanCreate = item.CanCreate,
                    CanUpdate = item.CanUpdate,
                    CanDelete = item.CanDelete
                });
            }
            else
            {
                row.CanView = item.CanView;
                row.CanCreate = item.CanCreate;
                row.CanUpdate = item.CanUpdate;
                row.CanDelete = item.CanDelete;
                row.UpdatedAt = DateTime.UtcNow;
            }
            finalViewIds.Add(item.SubMenuId);
        }

        // --- Sinkronkan ms_access_menu dari himpunan akhir ---
        var wantedMenuIds = (await _db.SubMenus
                .Where(s => finalViewIds.Contains(s.IdSubMenu))
                .Select(s => s.MenuId)
                .Distinct()
                .ToListAsync())
            .ToHashSet();

        var existingMenus = await _db.AccessMenus.Where(a => a.UserId == userId).ToListAsync();

        _db.AccessMenus.RemoveRange(existingMenus.Where(a => !wantedMenuIds.Contains(a.MenuId)));

        foreach (var menuId in wantedMenuIds)
        {
            if (!existingMenus.Any(a => a.MenuId == menuId))
                _db.AccessMenus.Add(new AccessMenu { UserId = userId, MenuId = menuId });
        }

        await _db.SaveChangesAsync();   // Semua perubahan tersimpan dalam satu transaksi
    }

    // ---------- Helper privat ----------

    private async Task<User> FindActiveUserAsync(int userId)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.IdUser == userId && u.DeletedAt == null);
        if (user == null)
            throw new ValidationException("User tidak ditemukan.");
        return user;
    }


        // ---------- SIDEBAR MILIK USER ----------
    // Hanya submenu yang user punya hak lihatnya; menu tanpa submenu seperti itu tidak ikut tampil
    public async Task<List<MyMenuDto>> GetMyMenusAsync(int userId)
    {
        var rows = await _db.AccessSubMenus
            .AsNoTracking()
            .Where(a => a.UserId == userId
                        && a.CanView
                        && a.SubMenu!.DeletedAt == null && a.SubMenu.IsActive
                        && a.SubMenu.Menu!.DeletedAt == null && a.SubMenu.Menu.IsActive)
            .Select(a => new
            {
                MenuId = a.SubMenu!.MenuId,
                MenuName = a.SubMenu.Menu!.MenuName,
                MenuIcon = a.SubMenu.Menu.Icon,
                MenuUrutan = a.SubMenu.Menu.Urutan,
                a.SubMenuId,
                SubMenuName = a.SubMenu.SubMenuName,
                a.SubMenu.Url,
                SubUrutan = a.SubMenu.Urutan,
                a.CanView,
                a.CanCreate,
                a.CanUpdate,
                a.CanDelete
            })
            .ToListAsync();

        // Kelompokkan per menu di memori, lalu urutkan menu dan submenu sesuai kolom Urutan
        return rows
            .GroupBy(r => new { r.MenuId, r.MenuName, r.MenuIcon, r.MenuUrutan })
            .OrderBy(g => g.Key.MenuUrutan).ThenBy(g => g.Key.MenuId)
            .Select(g => new MyMenuDto
            {
                IdMenu = g.Key.MenuId,
                MenuName = g.Key.MenuName,
                Icon = g.Key.MenuIcon,
                SubMenus = g.OrderBy(s => s.SubUrutan).ThenBy(s => s.SubMenuId)
                    .Select(s => new MySubMenuDto
                    {
                        IdSubMenu = s.SubMenuId,
                        SubMenuName = s.SubMenuName,
                        Url = s.Url,
                        CanView = s.CanView,
                        CanCreate = s.CanCreate,
                        CanUpdate = s.CanUpdate,
                        CanDelete = s.CanDelete
                    }).ToList()
            })
            .ToList();
    }
}