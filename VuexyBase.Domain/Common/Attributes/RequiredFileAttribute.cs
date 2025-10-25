using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;
using System.IO;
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
        }

        // Public properties for adapter access
        public bool IsRequired => _isRequired;
        public string[] AllowedExtensions => _allowedExtensions;
        public long MaxFileSize => _maxFileSize;

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var localizer = validationContext.GetRequiredService<IStringLocalizer>();
            var file = value as IFormFile;
            var fieldName = validationContext.DisplayName ?? validationContext.MemberName;

            if (_isRequired)
            {
                if (file == null || file.Length == 0)
                {
                    // رسالة الخطأ 1: مطلوب
                    return new ValidationResult(localizer["Required", fieldName]);
                }
            }

            if (file != null && file.Length > 0)
            {
                var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
                if (!_allowedExtensions.Contains(extension))
                {
                    // رسالة الخطأ 2: الامتداد
                    var allowed = string.Join(", ", _allowedExtensions);
                    return new ValidationResult(localizer["InvalidFileExtension", allowed]);
                }

                if (file.Length > _maxFileSize)
                {
                    // رسالة الخطأ 3: الحجم
                    return new ValidationResult(localizer["FileSizeTooLarge", "5 MB"]);
                }
            }

            return ValidationResult.Success!;
        }
    }
}