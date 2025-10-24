using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VuexyBase.Application.Application.ViewModels.MainCategory;
public class AdddCategoryViewModel
{
    [Required(ErrorMessage = "Please enter the Arabic name.")]
    [Display(Name = "Arabic Name")]
    public string NameAr { get; set; }

    [Required(ErrorMessage = "Please enter the English name.")]
    [Display(Name = "English Name")]
    public string NameEn { get; set; }

    [Required(ErrorMessage = "Please upload an image.")]
    [Display(Name = "Image")]
    public IFormFile Cover { get; set; }
}
