using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VuexyBase.Application.Application.ViewModels.SystemUsers
{
    public class AddSystemUserViewModel
    {
        [Required(ErrorMessage = "هذا الحقل مطلوب")]

        public string Name { get; set; }

        [Required(ErrorMessage = "هذا الحقل مطلوب")]

        public IFormFile Image { get; set; }

        [Required(ErrorMessage = "هذا الحقل مطلوب")]

        public string Email { get; set; }

        //[Required(ErrorMessage = "هذا الحقل مطلوب")]
        //[DataType(DataType.Password)]
        //[StringLength(100, ErrorMessage = "", MinimumLength = 6)]
        public string Password { get; set; } = "123456";
        [Required(ErrorMessage = "هذا الحقل مطلوب")]
     

        public string Phone { get; set; }
        [Required(ErrorMessage = "هذا الحقل مطلوب")]

        //public int RoleId { get; set; }
        public string RoleName { get; set; }




    }
}
