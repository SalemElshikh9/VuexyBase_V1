using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using VuexyBase.Domain.Common;
using VuexyBase.Domain.Common.Attributes;
using VuexyBase.Domain.Constants;

namespace VuexyBase.Application.Application.ViewModels.Country
{
    public sealed class AddCountryViewModel
    {
        [Required(ErrorMessage = "NameArRequired")]
        [RegularExpression(RegularExpressions.ArabicName, ErrorMessage = "InvalidName")]
        [Display(Name = "NameAr")]
        public string NameAr { get; set; } = string.Empty;

        [Required(ErrorMessage = "NameEnRequired")]
        [RegularExpression(RegularExpressions.EnglishName, ErrorMessage = "InvalidName")]
        [Display(Name = "NameEn")]
        public string NameEn { get; set; } = string.Empty;

        [Required(ErrorMessage = "Requierd")]
        [Display(Name = "Code")]
        public string Code { get; set; } = string.Empty;

        [RequiredFile(true)]
        [Display(Name = "Image")]
        public IFormFile Cover { get; set; }

        [Display(Name = "IsActive")]
        public bool IsActive { get; set; } = true;
    }
}
