using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using VuexyBase.Domain.Common;
using VuexyBase.Domain.Common.Attributes;
using VuexyBase.Domain.Constants;

namespace VuexyBase.Application.Application.ViewModels.MainCategory;

public class EditCategoryViewModel
{
    [Required]
    public int Id { get; set; }

    [Required(ErrorMessage = "NameArRequired")]
    [RegularExpression(RegularExpressions.Name, ErrorMessage = "InvalidName")]
    [Display(Name = "NameAr")]
    public string NameAr { get; set; } = string.Empty;

    [Required(ErrorMessage = "NameEnRequired")]
    [RegularExpression(RegularExpressions.Name, ErrorMessage = "InvalidName")]
    [Display(Name = "NameEn")]
    public string NameEn { get; set; } = string.Empty;

    [Display(Name = "Cover")]
    [RequiredFile(false)]
    public IFormFile? Cover { get; set; }

    // ✨ الخطوة 1: أضف هذا الحقل الجديد
    /// <summary>
    /// يحمل مسار الصورة الحالية لعرضها في نموذج التعديل.
    /// </summary>
    public string? ExistingImageUrl { get; set; }
}