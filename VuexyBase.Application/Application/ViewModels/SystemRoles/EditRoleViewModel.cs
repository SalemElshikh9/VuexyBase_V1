using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VuexyBase.Domain.Enums.Authorization;

namespace VuexyBase.Application.Application.ViewModels.SystemRoles
{
    public class EditRoleViewModel
    {
        public string Id { get; set; }

        [Required(ErrorMessage = "هذا الحقل مطلوب")]
        public string RoleName { get; set; }
        public List<string> SelectedPermissions { get; set; } = new();

        // For building the UI
        public List<Module> Modules { get; set; } = new();
    }
}
