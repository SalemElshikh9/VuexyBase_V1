using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Hosting;
using System.Text.Json;
using VuexyBase.Application.Application.DTOs;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.MenuConfiguration;

namespace VuexyBase.Application.Application.Services.Dashboard.MenuConfiguration
{
    

    public class MenuConfigurationService : IMenuConfigurationService
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _environment;
        private MenuConfigurationDto? _cachedConfiguration;
        private readonly object _lock = new object();

        public MenuConfigurationService(IConfiguration configuration, IWebHostEnvironment environment)
        {
            _configuration = configuration;
            _environment = environment;
        }

        public async Task<MenuConfigurationDto> GetMenuConfigurationAsync()
        {
            if (_cachedConfiguration != null)
                return _cachedConfiguration;

            lock (_lock)
            {
                if (_cachedConfiguration != null)
                    return _cachedConfiguration;

                try
                {
                    var configPath = Path.Combine(_environment.ContentRootPath, "menu-config.json");
                    
                    if (!File.Exists(configPath))
                    {
                        throw new FileNotFoundException($"Menu configuration file not found at: {configPath}");
                    }

                    var jsonContent = File.ReadAllText(configPath);
                    var configuration = JsonSerializer.Deserialize<MenuConfigurationDto>(jsonContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    if (configuration == null)
                    {
                        throw new InvalidOperationException("Failed to deserialize menu configuration");
                    }

                    _cachedConfiguration = configuration;
                    return _cachedConfiguration;
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException($"Failed to load menu configuration: {ex.Message}", ex);
                }
            }
        }

        public async Task<List<MenuItemDto>> GetSidebarMenuItemsAsync()
        {
            var config = await GetMenuConfigurationAsync();
            return config.MenuItems
                .Where(item => item.ShowInSidebar)
                .OrderBy(item => item.SidebarOrder)
                .ToList();
        }

        public async Task<List<MenuItemDto>> GetShortcutMenuItemsAsync()
        {
            var config = await GetMenuConfigurationAsync();
            return config.MenuItems
                .Where(item => item.ShowInShortcuts)
                .OrderBy(item => item.ShortcutOrder)
                .ToList();
        }

        public async Task<List<MenuGroupDto>> GetMenuGroupsAsync()
        {
            var config = await GetMenuConfigurationAsync();
            return config.MenuGroups
                .Where(group => group.ShowInSidebar)
                .OrderBy(group => group.Order)
                .ToList();
        }
    }
}
