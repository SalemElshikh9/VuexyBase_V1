using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VuexyBase.Application.Application.ViewModels.SystemRoles
{
    public class PermissionCategoryViewModel
    {
        public string CategoryName { get; set; }
        public List<PermissionViewModel> Permissions { get; set; } = new();
    }
}
