using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;
using System.IO; // <-- لا تنس إضافة هذا
using System.Linq;

namespace VuexyBase.Domain.Common.Attributes
{
    public class RequiredFileAttribute : ValidationAttribute
    {
        private readonly bool _isRequired;
        private readonly string[] _allowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private readonly long _maxFileSize = 5 * 1024 * 1024; // 5 MB

        public RequiredFileAttribute(bool isRequired = true)
        {
            _isRequired = isRequired;
            // لا نعدل أي شيء هنا، الكود الخاص بك سليم
        }

        // ✅ --- بداية الإضافة ---
        // اجعل الإعدادات عامة ليقرأها الـ Adapter
        public bool IsRequired => _isRequired;
        public string[] AllowedExtensions => _allowedExtensions;
        public long MaxFileSize => _maxFileSize;
        // ✅ --- نهاية الإضافة ---


        // دالة IsValid الخاصة بك سليمة 100% ولا تحتاج أي تعديل
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var localizer = validationContext.GetRequiredService<IStringLocalizer>();
            var file = value as IFormFile;
            var fieldName = validationContext.DisplayName ?? validationContext.MemberName;

            if (_isRequired)
            {
                if (file == null || file.Length == 0)
                {
                    return new ValidationResult(localizer["Required", fieldName]);
                }
            }

            if (file != null && file.Length > 0)
            {
                var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
                if (!_allowedExtensions.Contains(extension))
                {
                    var allowed = string.Join(", ", _allowedExtensions);
                    return new ValidationResult(localizer["InvalidFileExtension", allowed]);
                }

                if (file.Length > _maxFileSize)
                {
                    return new ValidationResult(localizer["FileSizeTooLarge", "5 MB"]);
                }
            }

            return ValidationResult.Success!;
        }
    }
}