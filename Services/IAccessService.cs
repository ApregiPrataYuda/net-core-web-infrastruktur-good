using backendCoreNet.DTOs;

namespace backendCoreNet.Services;

public interface IAccessService
{
    Task<UserAccessDto> GetUserAccessAsync(int userId);                                    // Semua submenu + hak user
    Task<UserAccessDto> SetUserAccessAsync(int userId, SaveUserAccessDto dto);             // Timpa semua hak user
    Task<UserAccessDto> SetSubMenuAccessAsync(int userId, int subMenuId, SaveAccessFlagsDto dto); // Ubah satu submenu
    Task<UserAccessDto> SetAllAccessAsync(int userId, SaveAccessFlagsDto dto, int? menuId);       // Centang semua
    Task<List<MyMenuDto>> GetMyMenusAsync(int userId);                                     // Sidebar milik user
}