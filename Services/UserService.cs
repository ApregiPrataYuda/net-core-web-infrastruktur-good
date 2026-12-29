using backendCoreNet.Data;
using backendCoreNet.DTOs;
using backendCoreNet.Helpers;
using backendCoreNet.Models;
using Microsoft.EntityFrameworkCore;

namespace backendCoreNet.Services;

public class UserService : IUserService
{
    private readonly AppDbContext _db;   // Disuntik oleh DI

    public UserService(AppDbContext db)
    {
        _db = db;
    }

    // ---------- DAFTAR (pagination + cari + filter) ----------
    public async Task<PagedResult<UserDto>> GetAllAsync(int page, int pageSize, string? search, int? roleId, bool? isActive)
    {
        var query = _db.Users.AsNoTracking().Where(u => u.DeletedAt == null);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search.Trim()}%";
            query = query.Where(u => EF.Functions.ILike(u.Fullname, pattern)
                                  || EF.Functions.ILike(u.Username, pattern)
                                  || EF.Functions.ILike(u.Email, pattern));
        }

        if (roleId.HasValue)
            query = query.Where(u => u.RoleId == roleId.Value);

        if (isActive.HasValue)
            query = query.Where(u => u.IsActive == isActive.Value);

        return await query
            .OrderBy(u => u.IdUser)
            .Select(u => new UserDto
            {
                IdUser = u.IdUser,
                Fullname = u.Fullname,
                Username = u.Username,
                Email = u.Email,
                Image = u.Image,
                RoleId = u.RoleId,
                RoleCode = u.Role!.KodeRole,
                RoleName = u.Role.RoleName,
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt
            })
            .ToPagedResultAsync(page, pageSize);
    }

    // ---------- AMBIL SATU ----------
    public async Task<UserDto> GetByIdAsync(int id)
    {
        var user = await _db.Users.AsNoTracking()
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.IdUser == id && u.DeletedAt == null);

        if (user == null)
            throw new ValidationException("User tidak ditemukan.");

        return ToDto(user);
    }

    // ---------- BUAT ----------
    public async Task<UserDto> CreateAsync(CreateUserDto dto)
    {
        var username = dto.Username.Trim();
        var email = dto.Email.Trim().ToLower();

        await EnsureRoleExistsAsync(dto.RoleId);
        await EnsureUniqueAsync(username, email, excludeId: null);

        var user = new User
        {
            Fullname = dto.Fullname.Trim(),
            Username = username,
            Email = email,
            Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),   // Simpan HASH, bukan password asli
            RoleId = dto.RoleId,
            IsActive = true
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return await GetByIdAsync(user.IdUser);
    }

    // ---------- UBAH ----------
    public async Task<UserDto> UpdateAsync(int id, UpdateUserDto dto, int currentUserId)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.IdUser == id && u.DeletedAt == null);
        if (user == null)
            throw new ValidationException("User tidak ditemukan.");

        // Admin tidak boleh mengunci dirinya sendiri
        if (id == currentUserId && !dto.IsActive)
            throw new ValidationException("Anda tidak bisa menonaktifkan akun Anda sendiri.");

        var username = dto.Username.Trim();
        var email = dto.Email.Trim().ToLower();

        await EnsureRoleExistsAsync(dto.RoleId);
        await EnsureUniqueAsync(username, email, excludeId: id);

        var wasActive = user.IsActive;

        user.Fullname = dto.Fullname.Trim();
        user.Username = username;
        user.Email = email;
        user.RoleId = dto.RoleId;
        user.IsActive = dto.IsActive;
        user.UpdatedAt = DateTime.UtcNow;

        // Baru dinonaktifkan -> cabut semua refresh token supaya tidak bisa memperbarui sesi
        if (wasActive && !dto.IsActive)
            await RevokeAllRefreshTokensAsync(id);

        await _db.SaveChangesAsync();

        return await GetByIdAsync(id);
    }

    // ---------- HAPUS (soft delete) ----------
    public async Task DeleteAsync(int id, int currentUserId)
    {
        if (id == currentUserId)
            throw new ValidationException("Anda tidak bisa menghapus akun Anda sendiri.");

        var user = await _db.Users.FirstOrDefaultAsync(u => u.IdUser == id && u.DeletedAt == null);
        if (user == null)
            throw new ValidationException("User tidak ditemukan.");

        user.DeletedAt = DateTime.UtcNow;   // Soft delete: baris tetap ada
        user.IsActive = false;

        await RevokeAllRefreshTokensAsync(id);
        await _db.SaveChangesAsync();
    }

    // ---------- Helper privat ----------

    private async Task EnsureRoleExistsAsync(int roleId)
    {
        var exists = await _db.Roles.AnyAsync(r => r.IdRole == roleId && r.DeletedAt == null);
        if (!exists)
            throw new ValidationException("Role tidak ditemukan.");
    }

    // Unik termasuk yang sudah dihapus, karena index unik di database ikut menghitungnya
    private async Task EnsureUniqueAsync(string username, string email, int? excludeId)
    {
        var usernameLower = username.ToLower();

        var usernameTaken = await _db.Users.AnyAsync(u =>
            u.Username.ToLower() == usernameLower && u.IdUser != excludeId);
        if (usernameTaken)
            throw new DuplicateDataException("Username sudah dipakai.");

        var emailTaken = await _db.Users.AnyAsync(u =>
            u.Email.ToLower() == email && u.IdUser != excludeId);
        if (emailTaken)
            throw new DuplicateDataException("Email sudah dipakai.");
    }

    // Menandai refresh token user sebagai dicabut (disimpan oleh SaveChanges pemanggil)
    private async Task RevokeAllRefreshTokensAsync(int userId)
    {
        var tokens = await _db.RefreshTokens
            .Where(t => t.UserId == userId && !t.IsRevoked)
            .ToListAsync();

        foreach (var t in tokens)
        {
            t.IsRevoked = true;
            t.RevokedAt = DateTime.UtcNow;
        }
    }

    private static UserDto ToDto(User u) => new()
    {
        IdUser = u.IdUser,
        Fullname = u.Fullname,
        Username = u.Username,
        Email = u.Email,
        Image = u.Image,
        RoleId = u.RoleId,
        RoleCode = u.Role?.KodeRole ?? "",
        RoleName = u.Role?.RoleName ?? "",
        IsActive = u.IsActive,
        CreatedAt = u.CreatedAt
    };
}