using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VuexyBase.Application.Application.ViewModels
{
    public abstract class BaseEntityViewModel
    {
        [Required(ErrorMessage = "Name (AR) is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name (AR) must be between 2 and 100 characters")]
        [Display(Name = "Name (AR)")]
        public string NameAr { get; set; }

        [Required(ErrorMessage = "Name (EN) is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name (EN) must be between 2 and 100 characters")]
        [Display(Name = "Name (EN)")]
        public string NameEn { get; set; }

        //[Required(ErrorMessage = "Status is required")]
        //[Display(Name = "Is Active")]
        //public bool IsActive { get; set; }
    }
}
