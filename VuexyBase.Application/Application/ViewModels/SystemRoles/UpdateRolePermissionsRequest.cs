using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VuexyBase.Application.Application.ViewModels.SystemRoles
{
    public class UpdateRolePermissionsRequest
    {
        public string RoleId { get; set; }

        public string RoleName { get; set; }
        public List<int> PermissionIds { get; set; } = new();
    }
}
