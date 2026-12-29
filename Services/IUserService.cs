using backendCoreNet.DTOs;
using backendCoreNet.Helpers;

namespace backendCoreNet.Services;

public interface IUserService
{
    Task<PagedResult<UserDto>> GetAllAsync(int page, int pageSize, string? search, int? roleId, bool? isActive);
    Task<UserDto> GetByIdAsync(int id);
    Task<UserDto> CreateAsync(CreateUserDto dto);
    Task<UserDto> UpdateAsync(int id, UpdateUserDto dto, int currentUserId);   // currentUserId = yang sedang login
    Task DeleteAsync(int id, int currentUserId);
}