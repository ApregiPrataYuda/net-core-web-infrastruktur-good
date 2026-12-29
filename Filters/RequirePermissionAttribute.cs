using System.Security.Claims;
using backendCoreNet.Data;
using backendCoreNet.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;

namespace backendCoreNet.Filters;

// Jenis aksi yang diperiksa (sesuai kolom can_view, can_create, can_update, can_delete)
public enum PermissionAction
{
    View,
    Create,
    Update,
    Delete
}

// Atribut yang dipasang di Controller/action, contoh:
// [RequirePermission("/api/roles", PermissionAction.Delete)]
// TypeFilterAttribute: membuat PermissionFilter lewat DI, sehingga AppDbContext otomatis disuntik
public class RequirePermissionAttribute : TypeFilterAttribute
{
    public RequirePermissionAttribute(string url, PermissionAction action)
        : base(typeof(PermissionFilter))
    {
        // Nilai ini diteruskan ke constructor PermissionFilter (url dan action)
        Arguments = new object[] { url, action };
    }
}

// Pemeriksa hak: berjalan SEBELUM action di Controller
public class PermissionFilter : IAsyncAuthorizationFilter
{
    private readonly AppDbContext _db;           // Disuntik oleh DI
    private readonly string _url;                // Kunci pencocokan ke ms_submenu.url
    private readonly PermissionAction _action;   // Aksi yang dibutuhkan

    public PermissionFilter(AppDbContext db, string url, PermissionAction action)
    {
        _db = db;
        _url = url.Trim().ToLower();             // Url di database disimpan huruf kecil
        _action = action;
    }

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        // 1. Siapa yang meminta? Ambil id user dari token
        var idClaim = context.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(idClaim, out var userId))
        {
            context.Result = Reject(StatusCodes.Status401Unauthorized, "Token tidak valid.");
            return;
        }

        // 2. Cari baris hak user ini untuk submenu dengan url tersebut
        //    ToLower() di kedua sisi: "/api/Users" di database tetap cocok dengan "/api/users" di kode
        var access = await _db.AccessSubMenus
            .AsNoTracking()                      // Hanya dibaca, tidak perlu dilacak
            .Where(a => a.UserId == userId
                        && a.SubMenu!.Url.ToLower() == _url
                        && a.SubMenu.DeletedAt == null
                        && a.SubMenu.IsActive)
            .FirstOrDefaultAsync();

        // 3. Periksa kolom yang sesuai dengan aksi
        var allowed = access != null && _action switch
        {
            PermissionAction.View => access.CanView,
            PermissionAction.Create => access.CanCreate,
            PermissionAction.Update => access.CanUpdate,
            PermissionAction.Delete => access.CanDelete,
            _ => false
        };

        // 4. Tidak boleh -> hentikan request di sini, Controller tidak dijalankan
        if (!allowed)
        {
            context.Result = Reject(StatusCodes.Status403Forbidden,
                "Anda tidak memiliki izin untuk melakukan aksi ini.");
        }
    }

    // Respons JSON seragam (ApiResponse)
    private static IActionResult Reject(int statusCode, string message)
    {
        return new ObjectResult(ApiResponse<object>.Fail(message)) { StatusCode = statusCode };
    }
}