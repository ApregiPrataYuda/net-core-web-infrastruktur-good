using backendCoreNet.DTOs;
using backendCoreNet.Helpers;

namespace backendCoreNet.Services;

public interface IRoleService
{
    Task<PagedResult<RoleDto>> GetAllAsync(int page, int pageSize, string? search);  // Role aktif, berhalaman
    Task<RoleDto> GetByIdAsync(int id);                                              // Satu role
    Task<RoleDto> CreateAsync(CreateRoleDto dto);                                    // Buat baru
    Task<RoleDto> UpdateAsync(int id, UpdateRoleDto dto);                            // Ubah
    Task DeleteAsync(int id);                                                        // Hapus (soft delete)
}