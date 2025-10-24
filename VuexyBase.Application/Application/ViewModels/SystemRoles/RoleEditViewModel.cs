using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VuexyBase.Application.Application.ViewModels.SystemRoles
{
    public class RoleEditViewModel
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public List<PermissionViewModel> Permissions { get; set; } = new();
        public List<PermissionViewModel> AllPermissions { get; set; } = new();
    }
}
