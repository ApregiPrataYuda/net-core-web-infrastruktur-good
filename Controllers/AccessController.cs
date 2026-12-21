using System.Security.Claims;
using backendCoreNet.DTOs;
using backendCoreNet.Filters;
using backendCoreNet.Helpers;
using backendCoreNet.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backendCoreNet.Controllers;

[Authorize]                        // Lapis 1: WAJIB membawa token valid ("siapa kamu?")
[ApiController]
[Route("api/[controller]")]        // Alamat dasar: /api/Access
public class AccessController : ControllerBase
{
    private readonly IAccessService _accessService;

    public AccessController(IAccessService accessService)
    {
        _accessService = accessService;
    }

    // GET /api/Access/my-menus -> sidebar milik user yang sedang login
    // SENGAJA tanpa [RequirePermission]: setiap user berhak memuat sidebar-nya sendiri
    [HttpGet("my-menus")]
    public async Task<IActionResult> GetMyMenus()
    {
        // Id user diambil dari token, bukan dari URL, jadi tidak bisa mengintip sidebar orang lain
        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(idClaim, out var userId))
            return Unauthorized(ApiResponse<object>.Fail("Token tidak valid."));

        var data = await _accessService.GetMyMenusAsync(userId);
        return Ok(ApiResponse<List<MyMenuDto>>.Ok(data));
    }

    // GET /api/Access/user/2 -> semua submenu + hak user 2
    // Lapis 2: hanya user yang punya hak lihat di submenu "Hak Akses"
    [HttpGet("user/{userId:int}")]
    [RequirePermission("/api/access", PermissionAction.View)]
    public async Task<IActionResult> GetUserAccess(int userId)
    {
        var data = await _accessService.GetUserAccessAsync(userId);
        return Ok(ApiResponse<UserAccessDto>.Ok(data));
    }

    // PUT /api/Access/user/2 -> timpa SEMUA hak user 2 (tombol Simpan)
    [HttpPut("user/{userId:int}")]
    [RequirePermission("/api/access", PermissionAction.Update)]
    public async Task<IActionResult> SetUserAccess(int userId, [FromBody] SaveUserAccessDto dto)
    {
        var data = await _accessService.SetUserAccessAsync(userId, dto);
        return Ok(ApiResponse<UserAccessDto>.Ok(data, "Hak akses berhasil disimpan"));
    }

    // PATCH /api/Access/user/2/submenu/3 -> ubah SATU submenu saja
    [HttpPatch("user/{userId:int}/submenu/{subMenuId:int}")]
    [RequirePermission("/api/access", PermissionAction.Update)]
    public async Task<IActionResult> SetSubMenuAccess(int userId, int subMenuId, [FromBody] SaveAccessFlagsDto dto)
    {
        var data = await _accessService.SetSubMenuAccessAsync(userId, subMenuId, dto);
        return Ok(ApiResponse<UserAccessDto>.Ok(data, "Hak submenu berhasil disimpan"));
    }

    // PUT /api/Access/user/2/all            -> centang/cabut SEMUA submenu
    // PUT /api/Access/user/2/all?menuId=1   -> centang/cabut semua submenu di menu 1 saja
    [HttpPut("user/{userId:int}/all")]
    [RequirePermission("/api/access", PermissionAction.Update)]
    public async Task<IActionResult> SetAllAccess(int userId, [FromBody] SaveAccessFlagsDto dto, [FromQuery] int? menuId)
    {
        var data = await _accessService.SetAllAccessAsync(userId, dto, menuId);
        return Ok(ApiResponse<UserAccessDto>.Ok(data, "Hak akses berhasil disimpan"));
    }
}