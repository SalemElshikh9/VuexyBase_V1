using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VuexyBase.Application.Application.ViewModels.SystemUsers
{
    public class UpdateSystemUserViewModel
    {
        public string Id { get; set; }
        [Required(ErrorMessage = "هذا الحقل مطلوب")]

        public string Name { get; set; }
        public IFormFile? Image { get; set; }

        [Required(ErrorMessage = "هذا الحقل مطلوب")]

        public string Email { get; set; }

        [DataType(DataType.Password)]
        public string? Password { get; set; }
        [Required(ErrorMessage = "هذا الحقل مطلوب")]

        public string Phone { get; set; }
        [Required(ErrorMessage = "هذا الحقل مطلوب")]

        //public int RoleId { get; set; }
        public string RoleName { get; set; }

    }
}
