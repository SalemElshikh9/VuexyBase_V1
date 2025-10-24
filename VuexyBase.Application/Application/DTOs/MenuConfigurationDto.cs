using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace VuexyBase.Application.Application.DTOs
{
    public class MenuConfigurationDto
    {
        public List<MenuItemDto> MenuItems { get; set; } = new();
        public List<MenuGroupDto> MenuGroups { get; set; } = new();
    }

    public class MenuItemDto
    {
        [Required]
        public int Controller { get; set; }
        
        [Required]
        public int Action { get; set; }
        
        [Required]
        public string Title { get; set; }
        
        public string TitleAr { get; set; }
        
        public string Description { get; set; }
        
        [Required]
        public string Icon { get; set; }
        
        public int SidebarOrder { get; set; }
        
        public int ShortcutOrder { get; set; }
        
        public bool ShowInSidebar { get; set; } = true;
        
        public bool ShowInShortcuts { get; set; } = true;
        
        public bool IsMainAction { get; set; } = true;
        
        public string? ParentMenu { get; set; }
        
        public string? Url { get; set; }
        
        // Computed properties
        public string FullUrl => !string.IsNullOrEmpty(Url) ? Url : $"/{GetControllerName()}/{GetActionName()}";
        
        // Helper methods to get display names from enum values
        public string GetControllerName()
        {
            if (Enum.IsDefined(typeof(VuexyBase.Domain.Enums.Shortcuts.ControllerNames), Controller))
            {
                var controllerEnum = (VuexyBase.Domain.Enums.Shortcuts.ControllerNames)Controller;
                var field = controllerEnum.GetType().GetField(controllerEnum.ToString());
                var attribute = field?.GetCustomAttributes(typeof(System.ComponentModel.DataAnnotations.DisplayAttribute), false)
                    .FirstOrDefault() as System.ComponentModel.DataAnnotations.DisplayAttribute;
                return attribute?.Name ?? controllerEnum.ToString();
            }
            return "Unknown";
        }
        
        public string GetActionName()
        {
            if (Enum.IsDefined(typeof(VuexyBase.Domain.Enums.Shortcuts.ActionNames), Action))
            {
                var actionEnum = (VuexyBase.Domain.Enums.Shortcuts.ActionNames)Action;
                var field = actionEnum.GetType().GetField(actionEnum.ToString());
                var attribute = field?.GetCustomAttributes(typeof(System.ComponentModel.DataAnnotations.DisplayAttribute), false)
                    .FirstOrDefault() as System.ComponentModel.DataAnnotations.DisplayAttribute;
                return attribute?.Name ?? actionEnum.ToString();
            }
            return "Unknown";
        }
        
        public string LocalizedTitle { get; set; } = string.Empty;
    }

    public class MenuGroupDto
    {
        [Required]
        public string Name { get; set; }
        
        [Required]
        public string Title { get; set; }
        
        public string TitleAr { get; set; }
        
        [Required]
        public string Icon { get; set; }
        
        public int Order { get; set; }
        
        public bool ShowInSidebar { get; set; } = true;
        
        public string LocalizedTitle { get; set; } = string.Empty;
    }
}
