using backendCoreNet.DTOs;
using backendCoreNet.Helpers;

namespace backendCoreNet.Services;

public interface ISubMenuService
{
    Task<PagedResult<SubMenuDto>> GetAllAsync(int page, int pageSize, string? search, int? menuId);
    Task<SubMenuDto> GetByIdAsync(int id);
    Task<SubMenuDto> CreateAsync(SaveSubMenuDto dto);
    Task<SubMenuDto> UpdateAsync(int id, SaveSubMenuDto dto);
    Task DeleteAsync(int id);
}