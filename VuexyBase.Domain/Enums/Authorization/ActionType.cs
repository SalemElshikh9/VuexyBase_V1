using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VuexyBase.Domain.Enums.Authorization
{
    public enum ActionType
    {
        [Display(Name = "قراءة")]
        Read = 1,
        [Display(Name = "أضافة")]
        Add = 2,
        [Display(Name = "تحديث")]
        Update = 3,
        [Display(Name = "حذف")]
        Delete = 4
    }
}
