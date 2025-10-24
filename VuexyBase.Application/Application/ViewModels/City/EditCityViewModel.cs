using System.ComponentModel.DataAnnotations;
using VuexyBase.Domain.Common;
using VuexyBase.Domain.Constants;

namespace VuexyBase.Application.Application.ViewModels.City
{
    public sealed class EditCityViewModel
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
        [Display(Name = "Country")]
        public int CountryId { get; set; }

        [Display(Name = "IsActive")]
        public bool IsActive { get; set; }
    }
}
