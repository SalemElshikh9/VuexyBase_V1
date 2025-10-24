using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VuexyBase.Application.Application.ViewModels.MuscleGroups
{
    public class AddMuscleGroupsViewModel
    {
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public IFormFile Image { get; set; }
    }
}
