using System.Security.Claims;
using backendCoreNet.DTOs;
using backendCoreNet.Helpers;
using backendCoreNet.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backendCoreNet.Controllers;

[ApiController]
[Route("api/[controller]")]        // Alamat dasar: /api/Auth
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    // POST /api/Auth/register  (terbuka untuk siapa saja)
    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        var data = await _authService.RegisterAsync(dto);
        return StatusCode(StatusCodes.Status201Created,
            ApiResponse<UserInfoDto>.Ok(data, "Registrasi berhasil"));
    }

    // POST /api/Auth/login  (terbuka untuk siapa saja)
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var data = await _authService.LoginAsync(dto);
        return Ok(ApiResponse<AuthResponseDto>.Ok(data, "Login berhasil"));
    }

    // POST /api/Auth/refresh-token  (terbuka: dipakai justru saat access token sudah kedaluwarsa)
    [AllowAnonymous]
    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequestDto dto)
    {
        var data = await _authService.RefreshAsync(dto.RefreshToken);
        return Ok(ApiResponse<AuthResponseDto>.Ok(data, "Token berhasil diperbarui"));
    }

    // POST /api/Auth/logout  (terbuka: refresh token itu sendiri sudah menjadi buktinya)
    [AllowAnonymous]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout([FromBody] RefreshTokenRequestDto dto)
    {
        await _authService.LogoutAsync(dto.RefreshToken);
        return Ok(ApiResponse<object>.Ok(new { }, "Logout berhasil"));
    }

    // POST /api/Auth/forgot-password  (terbuka: orang yang lupa password tentu belum bisa login)
    [AllowAnonymous]
    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
    {
        await _authService.ForgotPasswordAsync(dto);
        // Pesan SAMA baik email terdaftar maupun tidak (mencegah penebakan email)
        return Ok(ApiResponse<object>.Ok(new { },
            "Jika email terdaftar, tautan reset password telah dikirim."));
    }

    // POST /api/Auth/reset-password  (terbuka: buktinya adalah token dari email)
    [AllowAnonymous]
    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
    {
        await _authService.ResetPasswordAsync(dto);
        return Ok(ApiResponse<object>.Ok(new { }, "Password berhasil direset. Silakan login."));
    }

    // POST /api/Auth/change-password  (WAJIB membawa access token)
    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
    {
        // Id user dibaca dari TOKEN, bukan dari body: orang tidak bisa mengganti password user lain
        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(idClaim, out var userId))
            throw new UnauthorizedException("Token tidak valid.");

        await _authService.ChangePasswordAsync(userId, dto);
        return Ok(ApiResponse<object>.Ok(new { }, "Password berhasil diubah. Silakan login ulang."));
    }

    // GET /api/Auth/me  (WAJIB membawa access token)
    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        // User = identitas yang dibaca dari token oleh UseAuthentication
        var data = new
        {
            idUser = User.FindFirstValue(ClaimTypes.NameIdentifier),
            username = User.FindFirstValue(ClaimTypes.Name),
            email = User.FindFirstValue(ClaimTypes.Email),
            role = User.FindFirstValue(ClaimTypes.Role)
        };
        return Ok(ApiResponse<object>.Ok(data, "Data dari token"));
    }
}