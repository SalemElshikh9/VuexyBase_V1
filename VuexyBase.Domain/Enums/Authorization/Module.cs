using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VuexyBase.Domain.Enums.Authorization
{
    public enum Module
    {
        [Display(Name = "الأقسام الرئيسية")]
        Category = 1,
        [Display(Name = "الأقسام الفرعية")]
        SubCategory = 2,
        [Display(Name = "المدن")]
        City = 3,
    }
}
