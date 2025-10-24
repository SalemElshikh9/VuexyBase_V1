using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VuexyBase.Domain.Validations;

namespace VuexyBase.Application.Application.ViewModels.User
{
    public class AddUserViewModel
    {
        public string Name { get; set; }
        public IFormFile Image { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
    }
}
