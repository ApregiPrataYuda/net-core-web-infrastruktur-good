using System.Buffers.Text;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using backendCoreNet.Data;
using backendCoreNet.DTOs;
using backendCoreNet.Helpers;
using backendCoreNet.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace backendCoreNet.Services;

public class AuthService : IAuthService
{
    private const string DefaultRoleCode = "GUEST";   // Role bawaan untuk user yang baru register

    private readonly AppDbContext _db;
    private readonly JwtSettings _jwt;
    private readonly PasswordResetSettings _reset;
    private readonly IEmailService _email;
    private readonly ILogger<AuthService> _logger;

    // Semua yang dibutuhkan disuntik oleh DI
    public AuthService(
        AppDbContext db,
        IOptions<JwtSettings> jwtOptions,
        IOptions<PasswordResetSettings> resetOptions,
        IEmailService email,
        ILogger<AuthService> logger)
    {
        _db = db;
        _jwt = jwtOptions.Value;
        _reset = resetOptions.Value;
        _email = email;
        _logger = logger;
    }

    // ---------- REGISTER ----------
    public async Task<UserInfoDto> RegisterAsync(RegisterDto dto)
    {
        // Samakan format: huruf kecil, tanpa spasi di pinggir
        var username = dto.Username.Trim().ToLower();
        var email = dto.Email.Trim().ToLower();

        // Cek kembar (termasuk akun yang sudah di-soft-delete, karena index unik tetap menghitungnya)
        if (await _db.Users.AnyAsync(u => u.Username == username))
            throw new DuplicateDataException("Username sudah dipakai.");
        if (await _db.Users.AnyAsync(u => u.Email == email))
            throw new DuplicateDataException("Email sudah terdaftar.");

        // Ambil role bawaan; kalau belum ada, beri pesan yang jelas
        var role = await _db.Roles.FirstOrDefaultAsync(r => r.KodeRole == DefaultRoleCode && r.DeletedAt == null);
        if (role == null)
            throw new ValidationException($"Role bawaan '{DefaultRoleCode}' belum ada. Buat dulu lewat /api/Roles.");

        var user = new User
        {
            Fullname = dto.Fullname.Trim(),
            Username = username,
            Email = email,
            Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),   // Simpan HASH, bukan password asli
            RoleId = role.IdRole
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return ToUserInfo(user, role.KodeRole);
    }

    // ---------- LOGIN ----------
    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        // Isian bisa username ATAU email; samakan format dulu
        var login = dto.Username.Trim().ToLower();

        // Cari berdasarkan username ATAU email; sertakan data Role-nya
        var user = await _db.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => (u.Username == login || u.Email == login) && u.DeletedAt == null);

        // Pesan SENGAJA sama untuk "user tidak ada" dan "password salah",
        // supaya penyerang tidak bisa menebak username mana yang terdaftar
        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.Password))
            throw new UnauthorizedException("Username/email atau password salah.");

        if (!user.IsActive)
            throw new UnauthorizedException("Akun dinonaktifkan.");

        // Terbitkan access token + refresh token
        return await IssueTokensAsync(user);
    }

    // ---------- REFRESH ----------
    // Menukar refresh token dengan access token baru + refresh token baru (rotation)
    public async Task<AuthResponseDto> RefreshAsync(string refreshToken)
    {
        // Cari token di database, sertakan user dan role-nya
        var stored = await _db.RefreshTokens
            .Include(t => t.User).ThenInclude(u => u!.Role)
            .FirstOrDefaultAsync(t => t.Token == refreshToken);

        // Tidak ada / sudah dicabut / sudah kedaluwarsa -> tolak
        if (stored == null || !stored.IsActive)
            throw new UnauthorizedException("Refresh token tidak valid atau sudah kedaluwarsa. Silakan login ulang.");

        var user = stored.User;
        if (user == null || user.DeletedAt != null || !user.IsActive)
            throw new UnauthorizedException("Akun tidak aktif.");

        // ROTATION: token lama langsung dicabut, tidak bisa dipakai dua kali
        stored.IsRevoked = true;
        stored.RevokedAt = DateTime.UtcNow;

        // Terbitkan pasangan token baru (perubahan token lama ikut tersimpan dalam satu SaveChanges)
        return await IssueTokensAsync(user);
    }

    // ---------- LOGOUT ----------
    // Mencabut refresh token. Tidak error kalau token tidak ada (hasil akhirnya sama: tidak berlaku)
    public async Task LogoutAsync(string refreshToken)
    {
        var stored = await _db.RefreshTokens.FirstOrDefaultAsync(t => t.Token == refreshToken);

        if (stored != null && !stored.IsRevoked)
        {
            stored.IsRevoked = true;
            stored.RevokedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }
    }

    // ---------- UBAH PASSWORD ----------
    // userId datang dari token (diambil Controller), BUKAN dari body request
    public async Task ChangePasswordAsync(int userId, ChangePasswordDto dto)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.IdUser == userId && u.DeletedAt == null);
        if (user == null)
            throw new UnauthorizedException("Akun tidak ditemukan.");

        // Password saat ini harus benar (melindungi kalau perangkat user dipinjam orang lain)
        if (!BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, user.Password))
            throw new ValidationException("Password saat ini salah.");

        // Password baru tidak boleh sama dengan yang lama
        if (BCrypt.Net.BCrypt.Verify(dto.NewPassword, user.Password))
            throw new ValidationException("Password baru tidak boleh sama dengan password saat ini.");

        user.Password = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);   // Simpan hash baru
        user.UpdatedAt = DateTime.UtcNow;

        await RevokeAllRefreshTokensAsync(userId);   // Sesi di perangkat lain berakhir
        await _db.SaveChangesAsync();                // Password baru + pencabutan token tersimpan bersamaan
    }

    // ---------- LUPA PASSWORD ----------
    // Selalu selesai tanpa error, baik email terdaftar maupun tidak:
    // kalau responsnya berbeda, penyerang bisa mengecek email siapa yang terdaftar
    public async Task ForgotPasswordAsync(ForgotPasswordDto dto)
    {
        var email = dto.Email.Trim().ToLower();

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email && u.DeletedAt == null && u.IsActive);
        if (user == null)
            return;   // Diam-diam selesai

        // Matikan permintaan reset sebelumnya yang masih aktif (hanya token terbaru yang berlaku)
        var olds = await _db.PasswordResetTokens
            .Where(t => t.UserId == user.IdUser && t.UsedAt == null)
            .ToListAsync();
        foreach (var old in olds)
            old.UsedAt = DateTime.UtcNow;

        // Token asli: 32 byte acak, ditulis aman untuk URL. HANYA dikirim lewat email.
        var token = Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(32));

        _db.PasswordResetTokens.Add(new PasswordResetToken
        {
            UserId = user.IdUser,
            TokenHash = HashToken(token),   // Yang disimpan di database: hash-nya saja
            ExpiresAt = DateTime.UtcNow.AddMinutes(_reset.TokenExpiryMinutes)
        });
        await _db.SaveChangesAsync();

        // Tautan reset menuju halaman frontend
        var link = $"{_reset.FrontendResetUrl}?token={Uri.EscapeDataString(token)}";
        var body = $"<p>Halo {System.Net.WebUtility.HtmlEncode(user.Fullname)},</p>" +
                   $"<p>Kami menerima permintaan reset password. Klik tautan berikut (berlaku {_reset.TokenExpiryMinutes} menit):</p>" +
                   $"<p><a href=\"{link}\">{link}</a></p>" +
                   "<p>Kalau bukan Anda yang meminta, abaikan email ini.</p>";

        try
        {
            await _email.SendAsync(user.Email, "Reset password", body);
        }
        catch (Exception ex)
        {
            // Gagal kirim email dicatat di log, tapi tidak dibocorkan ke client
            _logger.LogError(ex, "Gagal mengirim email reset password ke user {IdUser}", user.IdUser);
        }
    }

    // ---------- RESET PASSWORD ----------
    public async Task ResetPasswordAsync(ResetPasswordDto dto)
    {
        // Hash token yang dikirim, lalu cocokkan dengan hash di database
        var hash = HashToken(dto.Token.Trim());

        var stored = await _db.PasswordResetTokens
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.TokenHash == hash);

        // Tidak ada / sudah dipakai / sudah kedaluwarsa -> pesan sama untuk semua kasus
        if (stored == null || !stored.IsActive)
            throw new ValidationException("Token reset tidak valid atau sudah kedaluwarsa.");

        var user = stored.User;
        if (user == null || user.DeletedAt != null || !user.IsActive)
            throw new ValidationException("Token reset tidak valid atau sudah kedaluwarsa.");

        user.Password = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        user.UpdatedAt = DateTime.UtcNow;

        stored.UsedAt = DateTime.UtcNow;                  // Sekali pakai
        await RevokeAllRefreshTokensAsync(user.IdUser);   // Semua sesi lama berakhir

        await _db.SaveChangesAsync();
    }

    // ---------- Helper privat ----------

    // Mencabut semua refresh token aktif milik satu user (perubahan disimpan oleh pemanggil)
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

    // SHA-256 dari token, ditulis sebagai teks heksadesimal
    private static string HashToken(string token)
    {
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    }

    // Membuat access token + refresh token, menyimpan refresh token, lalu menyusun respons
    private async Task<AuthResponseDto> IssueTokensAsync(User user)
    {
        var roleCode = user.Role?.KodeRole ?? "";
        var (accessToken, expiresAt) = BuildToken(user, roleCode);

        var refresh = new RefreshToken
        {
            UserId = user.IdUser,
            Token = GenerateRefreshToken(),
            ExpiresAt = DateTime.UtcNow.AddDays(_jwt.RefreshTokenExpiryDays)
        };
        _db.RefreshTokens.Add(refresh);
        await _db.SaveChangesAsync();   // Menyimpan refresh token baru (dan pencabutan token lama kalau ada)

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            ExpiresAt = expiresAt,
            RefreshToken = refresh.Token,
            RefreshTokenExpiresAt = refresh.ExpiresAt,
            User = ToUserInfo(user, roleCode)
        };
    }

    // Refresh token = 64 byte acak yang aman secara kriptografi, ditulis sebagai teks Base64
    private static string GenerateRefreshToken()
    {
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
    }

    // Membuat token JWT berisi identitas user (claims) dan ditandatangani dengan Key rahasia
    private (string Token, DateTime ExpiresAt) BuildToken(User user, string roleCode)
    {
        if (string.IsNullOrWhiteSpace(_jwt.Key) || _jwt.Key.Length < 32)
            throw new InvalidOperationException("Jwt:Key belum diatur atau kurang dari 32 karakter.");

        // Claims = isi token: data yang nanti bisa dibaca server dari token itu
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.IdUser.ToString()),   // Id user
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, roleCode)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiresAt = DateTime.UtcNow.AddMinutes(_jwt.ExpiryMinutes);

        var jwt = new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: _jwt.Audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: creds);

        return (new JwtSecurityTokenHandler().WriteToken(jwt), expiresAt);
    }

    private static UserInfoDto ToUserInfo(User u, string roleCode) => new()
    {
        IdUser = u.IdUser,
        Fullname = u.Fullname,
        Username = u.Username,
        Email = u.Email,
        RoleCode = roleCode
    };
}