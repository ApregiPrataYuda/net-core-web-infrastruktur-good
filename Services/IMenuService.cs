using backendCoreNet.DTOs;
using backendCoreNet.Helpers;

namespace backendCoreNet.Services;

public interface IMenuService
{
    Task<PagedResult<MenuDto>> GetAllAsync(int page, int pageSize, string? search);   // Menu aktif, berhalaman
    Task<List<MenuTreeDto>> GetTreeAsync();                                           // BARU: menu + submenu aktif
    Task<MenuDto> GetByIdAsync(int id);                                               // Satu menu
    Task<MenuDto> CreateAsync(SaveMenuDto dto);                                       // Buat baru
    Task<MenuDto> UpdateAsync(int id, SaveMenuDto dto);                               // Ubah
    Task DeleteAsync(int id);                                                         // Hapus (soft delete)
}