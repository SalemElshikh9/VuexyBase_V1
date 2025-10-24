using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VuexyBase.Application.Application.ViewModels.User
{
    public class UpdateUserViewModel
    {
        public string Id { get; set; }
        public string Name { get; set; }
        [ValidateNever]
        public IFormFile Image { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
    }
}
