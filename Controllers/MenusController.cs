using backendCoreNet.DTOs;
using backendCoreNet.Filters;
using backendCoreNet.Helpers;
using backendCoreNet.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backendCoreNet.Controllers;

[Authorize]                        // Lapis 1: WAJIB membawa token valid ("siapa kamu?")
[ApiController]
[Route("api/[controller]")]        // Alamat dasar: /api/Menus
public class MenusController : ControllerBase
{
    private readonly IMenuService _menuService;

    public MenusController(IMenuService menuService)
    {
        _menuService = menuService;
    }

    // GET /api/Menus?page=1&pageSize=10&search=master
    // Lapis 2: [RequirePermission] = "boleh melakukan aksi ini?"
    [HttpGet]
    [RequirePermission("/api/menus", PermissionAction.View)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null)
    {
        var data = await _menuService.GetAllAsync(page, pageSize, search);
        return Ok(ApiResponse<PagedResult<MenuDto>>.Ok(data));
    }

    // GET /api/Menus/tree  (menu + submenu untuk sidebar)
    // SENGAJA tanpa [RequirePermission]: sidebar harus bisa dimuat semua user yang login.
    // Nanti diganti endpoint "my-tree" yang hanya menampilkan menu milik user itu sendiri.
    [HttpGet("tree")]
    public async Task<IActionResult> GetTree()
    {
        var data = await _menuService.GetTreeAsync();
        return Ok(ApiResponse<List<MenuTreeDto>>.Ok(data));
    }

    // GET /api/Menus/1   ({id:int} = hanya cocok kalau isinya angka)
    [HttpGet("{id:int}")]
    [RequirePermission("/api/menus", PermissionAction.View)]
    public async Task<IActionResult> GetById(int id)
    {
        var data = await _menuService.GetByIdAsync(id);
        return Ok(ApiResponse<MenuDto>.Ok(data));
    }

    // POST /api/Menus
    [HttpPost]
    [RequirePermission("/api/menus", PermissionAction.Create)]
    public async Task<IActionResult> Create([FromBody] SaveMenuDto dto)
    {
        var data = await _menuService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = data.IdMenu },
            ApiResponse<MenuDto>.Ok(data, "Menu berhasil dibuat"));
    }

    // PUT /api/Menus/1
    [HttpPut("{id:int}")]
    [RequirePermission("/api/menus", PermissionAction.Update)]
    public async Task<IActionResult> Update(int id, [FromBody] SaveMenuDto dto)
    {
        var data = await _menuService.UpdateAsync(id, dto);
        return Ok(ApiResponse<MenuDto>.Ok(data, "Menu berhasil diubah"));
    }

    // DELETE /api/Menus/1
    [HttpDelete("{id:int}")]
    [RequirePermission("/api/menus", PermissionAction.Delete)]
    public async Task<IActionResult> Delete(int id)
    {
        await _menuService.DeleteAsync(id);
        return Ok(ApiResponse<object>.Ok(new { }, "Menu berhasil dihapus"));
    }
}