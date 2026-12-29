using System.Security.Claims;
using backendCoreNet.DTOs;
using backendCoreNet.Filters;
using backendCoreNet.Helpers;
using backendCoreNet.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backendCoreNet.Controllers;

[Authorize]                        // Lapis 1: WAJIB membawa token valid
[ApiController]
[Route("api/[controller]")]        // Alamat dasar: /api/Users
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    // Id user yang sedang login, diambil dari token (0 kalau tidak terbaca)
    private int CurrentUserId =>
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

    // GET /api/Users?page=1&pageSize=10&search=budi&roleId=2&isActive=true
    [HttpGet]
    [RequirePermission("/api/users", PermissionAction.View)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        [FromQuery] int? roleId = null,
        [FromQuery] bool? isActive = null)
    {
        var data = await _userService.GetAllAsync(page, pageSize, search, roleId, isActive);
        return Ok(ApiResponse<PagedResult<UserDto>>.Ok(data));
    }

    // GET /api/Users/1
    [HttpGet("{id:int}")]
    [RequirePermission("/api/users", PermissionAction.View)]
    public async Task<IActionResult> GetById(int id)
    {
        var data = await _userService.GetByIdAsync(id);
        return Ok(ApiResponse<UserDto>.Ok(data));
    }

    // POST /api/Users
    [HttpPost]
    [RequirePermission("/api/users", PermissionAction.Create)]
    public async Task<IActionResult> Create([FromBody] CreateUserDto dto)
    {
        var data = await _userService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = data.IdUser },
            ApiResponse<UserDto>.Ok(data, "User berhasil dibuat"));
    }

    // PUT /api/Users/1
    [HttpPut("{id:int}")]
    [RequirePermission("/api/users", PermissionAction.Update)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateUserDto dto)
    {
        var data = await _userService.UpdateAsync(id, dto, CurrentUserId);
        return Ok(ApiResponse<UserDto>.Ok(data, "User berhasil diubah"));
    }

    // DELETE /api/Users/1
    [HttpDelete("{id:int}")]
    [RequirePermission("/api/users", PermissionAction.Delete)]
    public async Task<IActionResult> Delete(int id)
    {
        await _userService.DeleteAsync(id, CurrentUserId);
        return Ok(ApiResponse<object>.Ok(new { }, "User berhasil dihapus"));
    }
}