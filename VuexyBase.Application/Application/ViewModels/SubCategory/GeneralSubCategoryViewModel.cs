using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VuexyBase.Application.Application.ViewModels.SubCategory
{
    public  class GeneralSubCategoryViewModel : BaseEntityViewModel
    {
        [Required(ErrorMessage = "Please choose the main category")]
        [Range(1, int.MaxValue, ErrorMessage = "Please choose a valid category")]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }
    }
}
