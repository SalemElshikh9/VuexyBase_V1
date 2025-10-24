using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VuexyBase.Application.Application.ViewModels.SystemUsers;

namespace VuexyBase.Application.Application.ViewModels.SystemRoles
{
    public class RoleViewModel
    {
        public string Id { get; set; }    // for edit
        public string Name { get; set; }

        public int UserCount { get; set; }

        public List<string> Modules { get; set; }

        public List<SystemUserViewModel> Users { get; set; }

        // All permissions available in the system
        public List<PermissionCheckBox> Permissions { get; set; } = new();
    }
}
