using backendCoreNet.DTOs;

namespace backendCoreNet.Services;

public interface IAuthService
{
    Task<UserInfoDto> RegisterAsync(RegisterDto dto);              // Daftar akun baru
    Task<AuthResponseDto> LoginAsync(LoginDto dto);                // Login: access token + refresh token
    Task<AuthResponseDto> RefreshAsync(string refreshToken);       // Tukar refresh token dengan token baru
    Task LogoutAsync(string refreshToken);                         // Cabut refresh token
    Task ChangePasswordAsync(int userId, ChangePasswordDto dto);   // Ubah password user yang login
    Task ForgotPasswordAsync(ForgotPasswordDto dto);               // BARU: kirim token reset lewat email
    Task ResetPasswordAsync(ResetPasswordDto dto);                 // BARU: pasang password baru dengan token
}