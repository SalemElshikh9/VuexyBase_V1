using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VuexyBase.Domain.Common;
using VuexyBase.Domain.Common.Attributes;
using VuexyBase.Domain.Constants;

namespace VuexyBase.Application.Application.ViewModels.Category
{
    public class AddCategoryViewModel
    {

        [Required(ErrorMessage = "Required")]
        [RegularExpression(RegularExpressions.ArabicName, ErrorMessage = "InvalidName")]
        [Display(Name = "NameAr")]

        public string NameAr { get; set; } = string.Empty;

        [Required(ErrorMessage = "Required")]
        [RegularExpression(RegularExpressions.EnglishName, ErrorMessage = "InvalidName")]
        [Display(Name = "NameEn")]
        public string NameEn { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        [RequiredFile()]

        [Display(Name = "Cover")]
        public IFormFile Cover { get; set; } = default!;

    }
}
