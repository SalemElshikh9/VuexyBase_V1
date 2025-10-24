using VuexyBase.Domain.Enums.Shortcuts;
using VuexyBase.Application.Application.DTOs;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;

namespace VuexyBase.Application.Application.Services
{
    public class MappingService : IMappingService
    {
        private readonly Dictionary<(ControllerNames, ActionNames), MenuItemDto> _menuConfigs;
        private readonly IWebHostEnvironment _environment;

        public MappingService(IWebHostEnvironment environment)
        {
            _environment = environment;
            _menuConfigs = LoadMenuConfigurations();
        }

        public string GetUrl(ControllerNames controller, ActionNames action, int? id = null)
        {
            var controllerName = GetDisplayName(controller);
            var actionName = GetDisplayName(action);
            
            // Debug logging
            System.Diagnostics.Debug.WriteLine($"GetUrl - Controller: {controller} ({controllerName}), Action: {action} ({actionName})");
            
            // Check if there's a custom URL in the config
            var config = GetMenuConfig(controller, action);
            if (config != null && !string.IsNullOrEmpty(config.Url))
            {
                return config.Url;
            }
            
            var baseUrl = $"/{controllerName}/{actionName}";
            
            if (id.HasValue)
            {
                baseUrl += $"/{id.Value}";
            }
            
            return baseUrl;
        }
        
        public string GetUrl(int controllerValue, int actionValue, int? id = null)
        {
            var controllerName = GetDisplayNameFromInt(typeof(ControllerNames), controllerValue);
            var actionName = GetDisplayNameFromInt(typeof(ActionNames), actionValue);
            
            // Debug logging
            System.Diagnostics.Debug.WriteLine($"GetUrl (int) - Controller: {controllerValue} ({controllerName}), Action: {actionValue} ({actionName})");
            
            // If we have invalid enum values, return a default URL
            if (controllerName == "Unknown" || actionName == "Unknown")
            {
                System.Diagnostics.Debug.WriteLine($"Invalid enum values detected - Controller: {controllerValue}, Action: {actionValue}");
                return "/Dashboard/Error/InvalidShortcut";
            }
            
            // Try to get the enum values for config lookup
            if (Enum.IsDefined(typeof(ControllerNames), controllerValue) && 
                Enum.IsDefined(typeof(ActionNames), actionValue))
            {
                var controller = (ControllerNames)controllerValue;
                var action = (ActionNames)actionValue;
                
                // Check if there's a custom URL in the config
                var config = GetMenuConfig(controller, action);
                if (config != null && !string.IsNullOrEmpty(config.Url))
                {
                    return config.Url;
                }
            }
            
            var baseUrl = $"/Dashboard/{controllerName}/{actionName}";
            
            if (id.HasValue)
            {
                baseUrl += $"/{id.Value}";
            }
            
            return baseUrl;
        }

        public string GetIcon(ControllerNames controller, ActionNames action)
        {
            var config = GetMenuConfig(controller, action);
            return config?.Icon ?? "ti ti-link";
        }

        public string GetTitle(ControllerNames controller, ActionNames action)
        {
            var config = GetMenuConfig(controller, action);
            return config?.Title ?? GetDisplayName(controller);
        }

        public string GetDescription(ControllerNames controller, ActionNames action)
        {
            var config = GetMenuConfig(controller, action);
            return config?.Description ?? $"Manage {GetDisplayName(controller).ToLower()}";
        }

        public List<(ControllerNames Controller, ActionNames Action)> GetAvailableShortcuts()
        {
            return _menuConfigs.Keys.ToList();
        }

        private MenuItemDto GetMenuConfig(ControllerNames controller, ActionNames action)
        {
            return _menuConfigs.TryGetValue((controller, action), out var config) ? config : null;
        }

        private Dictionary<(ControllerNames, ActionNames), MenuItemDto> LoadMenuConfigurations()
        {
            var configs = new Dictionary<(ControllerNames, ActionNames), MenuItemDto>();
            
            try
            {
                var configPath = Path.Combine(_environment.ContentRootPath, "menu-config.json");
                var jsonContent = File.ReadAllText(configPath);
                var menuConfig = JsonSerializer.Deserialize<MenuConfigurationDto>(jsonContent);

                foreach (var item in menuConfig.MenuItems)
                {
                    if (Enum.IsDefined(typeof(ControllerNames), item.Controller) &&
                        Enum.IsDefined(typeof(ActionNames), item.Action))
                    {
                        var controller = (ControllerNames)item.Controller;
                        var action = (ActionNames)item.Action;
                        configs[(controller, action)] = item;
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the exception if you have logging configured
                // For now, we'll use default configurations
            }

            return configs;
        }

        private string GetDisplayName(Enum enumValue)
        {
            var field = enumValue.GetType().GetField(enumValue.ToString());
            var attribute = field?.GetCustomAttribute<DisplayAttribute>();
            return attribute?.Name ?? enumValue.ToString();
        }
        
        private string GetDisplayNameFromInt(Type enumType, int value)
        {
            // Check if the value is valid for the enum
            if (!Enum.IsDefined(enumType, value))
            {
                // Return a default value for invalid enum values
                return "Unknown";
            }
            
            var enumValue = Enum.ToObject(enumType, value);
            var field = enumType.GetField(enumValue.ToString());
            var attribute = field?.GetCustomAttribute<DisplayAttribute>();
            return attribute?.Name ?? enumValue.ToString();
        }
    }
}
