using backendCoreNet.DTOs;
using backendCoreNet.Filters;
using backendCoreNet.Helpers;
using backendCoreNet.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backendCoreNet.Controllers;

[Authorize]                        // Lapis 1: WAJIB membawa token valid ("siapa kamu?")
[ApiController]
[Route("api/[controller]")]        // Alamat dasar: /api/Roles
public class RolesController : ControllerBase
{
    private readonly IRoleService _roleService;   // Yang disuntik adalah INTERFACE, bukan class-nya

    public RolesController(IRoleService roleService)
    {
        _roleService = roleService;
    }

    // GET /api/Roles?page=1&pageSize=10&search=admin
    // Lapis 2: [RequirePermission] = "boleh melakukan aksi ini?" (cek ke ms_access_submenu)
    [HttpGet]
    [RequirePermission("/api/roles", PermissionAction.View)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null)
    {
        var data = await _roleService.GetAllAsync(page, pageSize, search);
        return Ok(ApiResponse<PagedResult<RoleDto>>.Ok(data));
    }

    // GET /api/Roles/1
    [HttpGet("{id:int}")]
    [RequirePermission("/api/roles", PermissionAction.View)]
    public async Task<IActionResult> GetById(int id)
    {
        var data = await _roleService.GetByIdAsync(id);
        return Ok(ApiResponse<RoleDto>.Ok(data));
    }

    // POST /api/Roles
    [HttpPost]
    [RequirePermission("/api/roles", PermissionAction.Create)]
    public async Task<IActionResult> Create([FromBody] CreateRoleDto dto)
    {
        var data = await _roleService.CreateAsync(dto);
        // 201 Created + alamat data baru di header Location
        return CreatedAtAction(nameof(GetById), new { id = data.IdRole },
            ApiResponse<RoleDto>.Ok(data, "Role berhasil dibuat"));
    }

    // PUT /api/Roles/1
    [HttpPut("{id:int}")]
    [RequirePermission("/api/roles", PermissionAction.Update)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateRoleDto dto)
    {
        var data = await _roleService.UpdateAsync(id, dto);
        return Ok(ApiResponse<RoleDto>.Ok(data, "Role berhasil diubah"));
    }

    // DELETE /api/Roles/1
    [HttpDelete("{id:int}")]
    [RequirePermission("/api/roles", PermissionAction.Delete)]
    public async Task<IActionResult> Delete(int id)
    {
        await _roleService.DeleteAsync(id);
        return Ok(ApiResponse<object>.Ok(new { }, "Role berhasil dihapus"));
    }
}