using backendCoreNet.Data;
using backendCoreNet.DTOs;
using backendCoreNet.Helpers;
using backendCoreNet.Models;
using Microsoft.EntityFrameworkCore;

namespace backendCoreNet.Services;

public class RoleService : IRoleService
{
    private readonly AppDbContext _db;   // Disuntik oleh DI (didaftarkan lewat AddDbContext)

    public RoleService(AppDbContext db)
    {
        _db = db;
    }

    // Ambil role aktif dengan pagination dan pencarian opsional
    public async Task<PagedResult<RoleDto>> GetAllAsync(int page, int pageSize, string? search)
    {
        var query = _db.Roles.Where(r => r.DeletedAt == null);

        // Pencarian: cocokkan kode atau nama (ILike = tidak peka huruf besar-kecil di PostgreSQL)
        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search.Trim()}%";
            query = query.Where(r =>
                EF.Functions.ILike(r.KodeRole, pattern) ||
                EF.Functions.ILike(r.RoleName, pattern));
        }

        return await query
            .OrderBy(r => r.IdRole)
            .Select(r => new RoleDto            // Diterjemahkan langsung ke SQL
            {
                IdRole = r.IdRole,
                KodeRole = r.KodeRole,
                RoleName = r.RoleName,
                Description = r.Description
            })
            .ToPagedResultAsync(page, pageSize);
    }

    // Ambil satu role, error 400 kalau tidak ada
    public async Task<RoleDto> GetByIdAsync(int id)
    {
        var role = await FindActiveAsync(id);
        return ToDto(role);
    }

    public async Task<RoleDto> CreateAsync(CreateRoleDto dto)
    {
        var kode = dto.KodeRole.Trim().ToUpper();   // Rapikan: "admin " -> "ADMIN"

        // Cek kembar, termasuk yang sudah di-soft-delete (index unik di database tetap menghitungnya)
        var exists = await _db.Roles.AnyAsync(r => r.KodeRole == kode);
        if (exists)
            throw new DuplicateDataException($"Kode role '{kode}' sudah dipakai.");

        var role = new Role
        {
            KodeRole = kode,
            RoleName = dto.RoleName.Trim(),
            Description = dto.Description?.Trim()
        };

        _db.Roles.Add(role);
        await _db.SaveChangesAsync();   // INSERT dijalankan di sini; IdRole terisi otomatis

        return ToDto(role);
    }

    public async Task<RoleDto> UpdateAsync(int id, UpdateRoleDto dto)
    {
        var role = await FindActiveAsync(id);

        role.RoleName = dto.RoleName.Trim();
        role.Description = dto.Description?.Trim();

        await _db.SaveChangesAsync();   // UPDATE dijalankan di sini
        return ToDto(role);
    }

    // Soft delete: hanya mengisi DeletedAt, data tidak dihapus dari tabel
    public async Task DeleteAsync(int id)
    {
        var role = await FindActiveAsync(id);

        // Role yang masih dipakai user aktif tidak boleh dihapus
        var dipakai = await _db.Users.AnyAsync(u => u.RoleId == id && u.DeletedAt == null);
        if (dipakai)
            throw new ValidationException("Role masih dipakai oleh user, tidak bisa dihapus.");

        role.DeletedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }

    // ---------- Helper privat ----------

    // Cari role aktif berdasarkan id, lempar error kalau tidak ketemu
    private async Task<Role> FindActiveAsync(int id)
    {
        var role = await _db.Roles.FirstOrDefaultAsync(r => r.IdRole == id && r.DeletedAt == null);
        if (role == null)
            throw new ValidationException("Role tidak ditemukan.");
        return role;
    }

    // Ubah Model menjadi DTO (apa yang boleh dilihat client)
    private static RoleDto ToDto(Role r) => new()
    {
        IdRole = r.IdRole,
        KodeRole = r.KodeRole,
        RoleName = r.RoleName,
        Description = r.Description
    };
}