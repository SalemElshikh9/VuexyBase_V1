using VuexyBase.Application.Application.DTOs;

namespace VuexyBase.Application.Application.Contracts.Application.Dashboard.UserShortcut
{
    public interface IUserShortcutService
    {
        Task<List<UserShortcutDto>> GetUserShortcutsAsync(string userId);
        Task<UserShortcutDto> AddShortcutAsync(CreateUserShortcutDto dto);
        Task<bool> RemoveShortcutAsync(int shortcutId, string userId);
        Task<bool> UpdateShortcutOrderAsync(List<UpdateShortcutOrderDto> shortcuts);
        Task<List<AvailableShortcutDto>> GetAvailableShortcutsAsync(string userId = null);
        Task<bool> UpdateUserShortcutsAsync(string userId, List<AvailableShortcutDto> selectedShortcuts);
    }
}
