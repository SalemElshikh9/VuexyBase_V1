using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VuexyBase.Application.Application.Contracts.Application.Dashboard.SidebarMenu
{
    public interface ISidebarMenuService
    {
        Task<string> GenerateSidebarMenuHtmlAsync(string currentPath, string currentCulture);
    }
}
