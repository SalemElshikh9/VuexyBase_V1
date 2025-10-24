using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using VuexyBase.Domain.Common;

namespace VuexyBase.Domain.Common.Examples
{
    /// <summary>
    /// Example DTO demonstrating the documentation attributes
    /// </summary>
    public class ExampleDto
    {
        [Doc("اسم المستخدم", "Ahmed", true)]
        [Required]
        public string UserName { get; set; }

        [Doc("رقم الهاتف (سعودي)", "0556258539", true)]
        [Required]
        public string Phone { get; set; }

        [Doc("البريد الإلكتروني", "example@email.com")]
        public string Email { get; set; }

        [Doc("صورة الملف الشخصي", "profile.jpg")]
        public IFormFile Image { get; set; }

        [Doc("كلمة المرور", "123456", true)]
        [Required]
        public string Password { get; set; }

        [Doc("تأكيد كلمة المرور", "123456", true)]
        [Required]
        public string ConfirmPassword { get; set; }

        [Doc("معرف المدينة", "1", true)]
        [Required]
        public int CityId { get; set; }

        [Doc("خط العرض (الموقع الجغرافي)", "24.7136", true)]
        [Required]
        public double Lat { get; set; }

        [Doc("خط الطول (الموقع الجغرافي)", "46.6753", true)]
        [Required]
        public double Lng { get; set; }

        [Doc("بيانات الجهاز", "{\"deviceId\": \"device123\", \"deviceType\": 1, \"projectName\": \"Fasel\"}", true)]
        [Required]
        public object Device { get; set; }

        // Example of property without Doc attribute
        public DateTime CreatedAt { get; set; }

        // Example of nullable property
        public int? OptionalId { get; set; }

        // Example of array property
        public string[] Tags { get; set; }
    }
}
