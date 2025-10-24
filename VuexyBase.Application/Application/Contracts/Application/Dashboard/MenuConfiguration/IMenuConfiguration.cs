using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VuexyBase.Application.Application.DTOs;

namespace VuexyBase.Application.Application.Contracts.Application.Dashboard.MenuConfiguration
{
    public interface IMenuConfigurationService
    {
        Task<MenuConfigurationDto> GetMenuConfigurationAsync();
        Task<List<MenuItemDto>> GetSidebarMenuItemsAsync();
        Task<List<MenuItemDto>> GetShortcutMenuItemsAsync();
        Task<List<MenuGroupDto>> GetMenuGroupsAsync();
    }
}
