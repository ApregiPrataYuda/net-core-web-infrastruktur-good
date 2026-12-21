using backendCoreNet.DTOs;
using backendCoreNet.Filters;
using backendCoreNet.Helpers;
using backendCoreNet.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backendCoreNet.Controllers;

[Authorize]                        // Lapis 1: WAJIB membawa token valid ("siapa kamu?")
[ApiController]
[Route("api/[controller]")]        // Alamat dasar: /api/SubMenus
public class SubMenusController : ControllerBase
{
    private readonly ISubMenuService _subMenuService;

    public SubMenusController(ISubMenuService subMenuService)
    {
        _subMenuService = subMenuService;
    }

    // GET /api/SubMenus?page=1&pageSize=10&search=roles&menuId=1
    // Lapis 2: [RequirePermission] = "boleh melakukan aksi ini?"
    [HttpGet]
    [RequirePermission("/api/submenus", PermissionAction.View)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        [FromQuery] int? menuId = null)
    {
        var data = await _subMenuService.GetAllAsync(page, pageSize, search, menuId);
        return Ok(ApiResponse<PagedResult<SubMenuDto>>.Ok(data));
    }

    // GET /api/SubMenus/1
    [HttpGet("{id:int}")]
    [RequirePermission("/api/submenus", PermissionAction.View)]
    public async Task<IActionResult> GetById(int id)
    {
        var data = await _subMenuService.GetByIdAsync(id);
        return Ok(ApiResponse<SubMenuDto>.Ok(data));
    }

    // POST /api/SubMenus
    [HttpPost]
    [RequirePermission("/api/submenus", PermissionAction.Create)]
    public async Task<IActionResult> Create([FromBody] SaveSubMenuDto dto)
    {
        var data = await _subMenuService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = data.IdSubMenu },
            ApiResponse<SubMenuDto>.Ok(data, "Submenu berhasil dibuat"));
    }

    // PUT /api/SubMenus/1
    [HttpPut("{id:int}")]
    [RequirePermission("/api/submenus", PermissionAction.Update)]
    public async Task<IActionResult> Update(int id, [FromBody] SaveSubMenuDto dto)
    {
        var data = await _subMenuService.UpdateAsync(id, dto);
        return Ok(ApiResponse<SubMenuDto>.Ok(data, "Submenu berhasil diubah"));
    }

    // DELETE /api/SubMenus/1
    [HttpDelete("{id:int}")]
    [RequirePermission("/api/submenus", PermissionAction.Delete)]
    public async Task<IActionResult> Delete(int id)
    {
        await _subMenuService.DeleteAsync(id);
        return Ok(ApiResponse<object>.Ok(new { }, "Submenu berhasil dihapus"));
    }
}