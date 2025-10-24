using Microsoft.AspNetCore.Mvc;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.MenuConfiguration;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.SidebarMenu;
using VuexyBase.Application.Application.DTOs;

namespace VuexyBase.Application.Application.Services.Dashboard.SidebarMenu
{
    
    public class SidebarMenuService : ISidebarMenuService
    {
        private readonly IMenuConfigurationService _menuConfigurationService;

        public SidebarMenuService(IMenuConfigurationService menuConfigurationService)
        {
            _menuConfigurationService = menuConfigurationService;
        }

        public async Task<string> GenerateSidebarMenuHtmlAsync(string currentPath, string currentCulture)
        {
            var menuItems = await _menuConfigurationService.GetSidebarMenuItemsAsync();
            var menuGroups = await _menuConfigurationService.GetMenuGroupsAsync();

            var html = new System.Text.StringBuilder();

            // Group menu items by their parent menu
            var groupedItems = menuItems.GroupBy(item => item.ParentMenu ?? "root")
                                      .ToDictionary(g => g.Key, g => g.ToList());

            // Process root items (no parent)
            if (groupedItems.ContainsKey("root"))
            {
                foreach (var item in groupedItems["root"])
                {
                    html.AppendLine(GenerateMenuItemHtml(item, currentPath, currentCulture));
                }
            }

            // Process grouped items
            foreach (var group in menuGroups.OrderBy(g => g.Order))
            {
                if (groupedItems.ContainsKey(group.Name))
                {
                    html.AppendLine(GenerateMenuGroupHtml(group, groupedItems[group.Name], currentPath, currentCulture));
                }
            }

            return html.ToString();
        }

        private string GenerateMenuItemHtml(MenuItemDto item, string currentPath, string currentCulture)
        {
            // Use the FullUrl property which handles both custom URLs and enum-based URLs
            var itemUrl = item.FullUrl;
            
            // More specific active state checking
            var isActive = currentPath.Equals(itemUrl, StringComparison.OrdinalIgnoreCase) || 
                          currentPath.StartsWith(itemUrl, StringComparison.OrdinalIgnoreCase) && itemUrl != "/";
            
            var activeClass = isActive ? " active open" : "";
            var localizedTitle = GetLocalizedTitle(item, currentCulture);

            return $@"
                <li class=""menu-item{activeClass}"">
                    <a href=""{itemUrl}"" class=""menu-link"">
                        <i class=""menu-icon tf-icons {item.Icon}""></i>
                        <div>{localizedTitle}</div>
                    </a>
                </li>";
        }

        private string GenerateMenuGroupHtml(MenuGroupDto group, List<MenuItemDto> items, string currentPath, string currentCulture)
        {
            var isGroupActive = items.Any(item => {
                var itemUrl = item.FullUrl;
                return currentPath.Equals(itemUrl, StringComparison.OrdinalIgnoreCase) || 
                       currentPath.StartsWith(itemUrl, StringComparison.OrdinalIgnoreCase) && itemUrl != "/";
            });
            var activeClass = isGroupActive ? " active open" : "";
            var localizedGroupTitle = GetLocalizedGroupTitle(group, currentCulture);

            var html = new System.Text.StringBuilder();
            
            html.AppendLine($@"
                <li class=""menu-item{activeClass}"">
                    <a href=""javascript:void(0);"" class=""menu-link menu-toggle"">
                        <i class=""menu-icon tf-icons {group.Icon}""></i>
                        <div>{localizedGroupTitle}</div>
                    </a>
                    <ul class=""menu-sub"">");

            foreach (var item in items.OrderBy(i => i.SidebarOrder))
            {
                var isItemActive = currentPath.StartsWith($"/{item.GetControllerName()}");
                var itemActiveClass = isItemActive ? " active" : "";
                var localizedTitle = GetLocalizedTitle(item, currentCulture);

                html.AppendLine($@"
                        <li class=""menu-item{itemActiveClass}"">
                            <a href=""{item.FullUrl}"" class=""menu-link"">
                                <div>{localizedTitle}</div>
                            </a>
                        </li>");
            }

            html.AppendLine(@"
                    </ul>
                </li>");

            return html.ToString();
        }

        private string GetLocalizedTitle(MenuItemDto item, string currentCulture)
        {
            return currentCulture == "ar" && !string.IsNullOrEmpty(item.TitleAr) 
                ? item.TitleAr 
                : item.Title;
        }

        private string GetLocalizedGroupTitle(MenuGroupDto group, string currentCulture)
        {
            return currentCulture == "ar" && !string.IsNullOrEmpty(group.TitleAr) 
                ? group.TitleAr 
                : group.Title;
        }
    }
}
