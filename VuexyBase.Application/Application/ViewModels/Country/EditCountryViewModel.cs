using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using VuexyBase.Domain.Common;
using VuexyBase.Domain.Common.Attributes;
using VuexyBase.Domain.Constants;

namespace VuexyBase.Application.Application.ViewModels.Country
{
    public sealed class EditCountryViewModel
    {
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "NameArRequired")]
        [RegularExpression(RegularExpressions.ArabicName, ErrorMessage = "InvalidName")]
        [Display(Name = "NameAr")]
        public string NameAr { get; set; } = string.Empty;

        [Required(ErrorMessage = "NameEnRequired")]
        [RegularExpression(RegularExpressions.EnglishName, ErrorMessage = "InvalidName")]
        [Display(Name = "NameEn")]
        public string NameEn { get; set; } = string.Empty;

        [Required(ErrorMessage = "Required")]
        [Display(Name = "Code")]
        public string Code { get; set; } = string.Empty;

        [Display(Name = "Cover")]
        [RequiredFile(false)]
        public IFormFile? Cover { get; set; }

        /// <summary>
        /// يحمل مسار الصورة الحالية لعرضها في نموذج التعديل.
        /// </summary>
        public string? ExistingImageUrl { get; set; }

        [Display(Name = "IsActive")]
        public bool IsActive { get; set; }
    }
}
