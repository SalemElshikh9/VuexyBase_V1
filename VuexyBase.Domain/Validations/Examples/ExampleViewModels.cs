using VuexyBase.Domain.Validations;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace VuexyBase.Domain.Validations.Examples
{
    /// <summary>
    /// Example ViewModel demonstrating the usage of custom validation attributes
    /// </summary>
    public class UserRegistrationExampleViewModel
    {
        [ValidSaudiPhone]
        [Display(Name = "رقم الجوال")]
        public string PhoneNumber { get; set; } = string.Empty;

        [ValidEmail]
        [Display(Name = "البريد الإلكتروني")]
        public string Email { get; set; } = string.Empty;

        [TextValid(2, 50)]
        [Display(Name = "الاسم الكامل")]
        public string FullName { get; set; } = string.Empty;

        [ValidPassword(MinLength = 8)]
        [Display(Name = "كلمة المرور")]
        public string Password { get; set; } = string.Empty;

        [ConfirmPassword("Password")]
        [Display(Name = "تأكيد كلمة المرور")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [ValidSaudiNationalId]
        [Display(Name = "رقم الهوية")]
        public string NationalId { get; set; } = string.Empty;

        [ValidSaudiCommercialRegistration("no")] // Optional
        [Display(Name = "السجل التجاري")]
        public string? CommercialRegistration { get; set; }

        [ValidLink("no")] // Optional
        [Display(Name = "الموقع الإلكتروني")]
        public string? Website { get; set; }

        [ValidTaxNumber("no")] // Optional
        [Display(Name = "الرقم الضريبي")]
        public string? TaxNumber { get; set; }

        [Lat("no")] // Optional
        [Display(Name = "خط العرض")]
        public double? Latitude { get; set; }

        [Lng("no")] // Optional
        [Display(Name = "خط الطول")]
        public double? Longitude { get; set; }

        [Today("no")] // Optional
        [Display(Name = "تاريخ الميلاد")]
        public DateTime? BirthDate { get; set; }

        [ValidImages(1, 3, "jpg", "png", "jpeg")]
        [Display(Name = "الصور الشخصية")]
        public IFormFileCollection? ProfileImages { get; set; }

        [ValidPdfFiles(0, 2)] // Optional PDFs
        [Display(Name = "المستندات")]
        public List<IFormFile>? Documents { get; set; }
    }

    /// <summary>
    /// Example ViewModel for date comparison validation
    /// </summary>
    public class EventExampleViewModel
    {
        [Today]
        [Display(Name = "تاريخ البداية")]
        public DateTime StartDate { get; set; }

        [CompareDate("StartDate")]
        [Display(Name = "تاريخ النهاية")]
        public DateTime EndDate { get; set; }

        [Require("يرجى إدخال عنوان الحدث")]
        [TextValid(5, 200)]
        [Display(Name = "عنوان الحدث")]
        public string EventTitle { get; set; } = string.Empty;

        [ValidNumber(1, 1000)]
        [Display(Name = "عدد المشاركين")]
        public int MaxParticipants { get; set; }
    }
}
