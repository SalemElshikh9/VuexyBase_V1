using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VuexyBase.Application.Application.ViewModels.SystemRoles
{
    public class PermissionCheckBox
    {
        public int PermissionId { get; set; }

        public string ModuleName { get; set; }
        public string ActionName { get; set; }
        public string DisplayName { get; set; }
        public bool IsSelected { get; set; }
    }
}
