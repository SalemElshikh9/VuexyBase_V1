using VuexyBase.Application.Application.Contracts.Application.Dashboard.MenuConfiguration;
using VuexyBase.Application.Application.DTOs;
using VuexyBase.Domain.Enums.Shortcuts;

namespace VuexyBase.Application.Application.Services
{
    public class DefaultShortcutsService
    {
        private readonly IMenuConfigurationService _menuConfigurationService;

        public DefaultShortcutsService(IMenuConfigurationService menuConfigurationService)
        {
            _menuConfigurationService = menuConfigurationService;
        }

        public async Task<List<AvailableShortcutDto>> GetDefaultShortcutsAsync()
        {
            var menuItems = await _menuConfigurationService.GetShortcutMenuItemsAsync();
            
            return menuItems.Select(item => new AvailableShortcutDto
            {
                Title = item.Title,
                Description = item.Description ?? string.Empty,
                Url = item.FullUrl,
                Icon = $"<i class=\"{item.Icon} fs-4\"></i>",
                ControllerName = (ControllerNames)item.Controller,
                ActionName = (ActionNames)item.Action
            }).ToList();
        }

        // Keep the static method for backward compatibility, but mark as obsolete
        [Obsolete("Use GetDefaultShortcutsAsync() instead")]
        public static List<AvailableShortcutDto> GetDefaultShortcuts()
        {
            return new List<AvailableShortcutDto>
            {
                new AvailableShortcutDto
                {
                    Title = "System Role",
                    Description = "Manage system roles",
                    Url = "/SystemRole",
                    Icon = "<i class=\"ti ti-calendar fs-4\"></i>",
                    ControllerName = ControllerNames.SystemRole,
                    ActionName = ActionNames.Index
                },
                new AvailableShortcutDto
                {
                    Title = "Categories",
                    Description = "Manage categories",
                    Url = "/CategoryJs",
                    Icon = "<i class=\"ti ti-file-invoice fs-4\"></i>",
                    ControllerName = ControllerNames.CategoryJs,
                    ActionName = ActionNames.Index
                },
                new AvailableShortcutDto
                {
                    Title = "Cities",
                    Description = "Manage cities",
                    Url = "/City",
                    Icon = "<i class=\"ti ti-map-pin fs-4\"></i>",
                    ControllerName = ControllerNames.City,
                    ActionName = ActionNames.Index
                },
                new AvailableShortcutDto
                {
                    Title = "Users",
                    Description = "Manage users",
                    Url = "/Client",
                    Icon = "<i class=\"ti ti-users fs-4\"></i>",
                    ControllerName = ControllerNames.Client,
                    ActionName = ActionNames.Index
                },
                new AvailableShortcutDto
                {
                    Title = "System Users",
                    Description = "Manage system users",
                    Url = "/SystemUsers",
                    Icon = "<i class=\"ti ti-user-star fs-4\"></i>",
                    ControllerName = ControllerNames.SystemUsers,
                    ActionName = ActionNames.Index
                },
                new AvailableShortcutDto
                {
                    Title = "Settings",
                    Description = "Application settings",
                    Url = "/Setting/UpdateSetting/1",
                    Icon = "<i class=\"ti ti-settings fs-4\"></i>",
                    ControllerName = ControllerNames.Setting,
                    ActionName = ActionNames.UpdateSetting
                },
                new AvailableShortcutDto
                {
                    Title = "Advertisements",
                    Description = "Manage advertisements",
                    Url = "/Advertisment",
                    Icon = "<i class=\"ti ti-slideshow fs-4\"></i>",
                    ControllerName = ControllerNames.Advertisment,
                    ActionName = ActionNames.Index
                },
                new AvailableShortcutDto
                {
                    Title = "Notifications",
                    Description = "View notifications",
                    Url = "/Notifications",
                    Icon = "<i class=\"ti ti-bell fs-4\"></i>",
                    ControllerName = ControllerNames.Notifications,
                    ActionName = ActionNames.Index
                }
            };
        }
    }
}
