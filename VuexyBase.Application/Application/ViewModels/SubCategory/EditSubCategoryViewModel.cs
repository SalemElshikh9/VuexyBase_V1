using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using VuexyBase.Domain.Common;
using VuexyBase.Domain.Common.Attributes;
using VuexyBase.Domain.Constants;

namespace VuexyBase.Application.Application.ViewModels.SubCategory
{
    public class EditSubCategoryViewModel
    {
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "Required")]
        [RegularExpression(RegularExpressions.ArabicName, ErrorMessage = "InvalidName")]
        [Display(Name = "NameAr")]
        public string NameAr { get; set; } = string.Empty;

        [Required(ErrorMessage = "Required")]
        [RegularExpression(RegularExpressions.EnglishName, ErrorMessage = "InvalidName")]
        [Display(Name = "NameEn")]
        public string NameEn { get; set; } = string.Empty;

        [Required(ErrorMessage = "Required")]
        [Display(Name = "MainCategory")]
        public int CategoryId { get; set; }

        // للعرض في الـ View
        public List<SelectListItem>? MainCategories { get; set; }
    }
}
