using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;

namespace VuexyBase.Domain.Validations
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public sealed class ValidPdfFilesAttribute : ValidationAttribute
    {
        private string? _requiredMessage;
        private string? _invalidFormatMessage;
        private string? _countMessage;

        /// <summary>Whether the field is required (default true unless constructor says otherwise).</summary>
        public bool IsRequired { get; }

        /// <summary>Minimum number of files required.</summary>
        public int MinCount { get; }

        /// <summary>Maximum number of files allowed.</summary>
        public int MaxCount { get; }

        /// <summary>Localized "required" message (overridable).</summary>
        public string RequiredMessage
        {
            get => _requiredMessage ?? (LanguageHelper.IsArabic ? "يرجى إرفاق ملفات PDF." : "Please attach PDF files.");
            set => _requiredMessage = value;
        }

        /// <summary>Localized "invalid format" message (overridable).</summary>
        public string InvalidFormatMessage
        {
            get => _invalidFormatMessage ?? (LanguageHelper.IsArabic ? "يجب أن تكون جميع الملفات بصيغة PDF." : "All files must be in PDF format.");
            set => _invalidFormatMessage = value;
        }

        /// <summary>Localized "count" message (overridable).</summary>
        public string CountMessage
        {
            get => _countMessage ?? (LanguageHelper.IsArabic 
                ? $"يجب إرفاق بين {MinCount} و {MaxCount} ملف PDF." 
                : $"Must attach between {MinCount} and {MaxCount} PDF files.");
            set => _countMessage = value;
        }

        public ValidPdfFilesAttribute(int minCount, int maxCount) : this(minCount, maxCount, "yes") { }
        
        public ValidPdfFilesAttribute(int minCount, int maxCount, string required)
        {
            MinCount = minCount;
            MaxCount = maxCount;
            IsRequired = !string.Equals(required, "n", StringComparison.OrdinalIgnoreCase);
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext _)
        {
            if (value == null)
                return IsRequired ? new ValidationResult(RequiredMessage) : ValidationResult.Success;

            if (value is List<IFormFile> files)
            {
                // Check count
                if (files.Count < MinCount || files.Count > MaxCount)
                    return new ValidationResult(CountMessage);

                // Check file formats
                foreach (var file in files)
                {
                    if (file == null || file.Length == 0)
                        continue;

                    var extension = Path.GetExtension(file.FileName)?.ToLowerInvariant();
                    if (extension != ".pdf")
                        return new ValidationResult(InvalidFormatMessage);
                }

                return ValidationResult.Success;
            }

            return new ValidationResult(InvalidFormatMessage);
        }

        public void AddValidation(ClientModelValidationContext context)
        {
            Merge(context.Attributes, "data-val", "true");
            if (IsRequired) Merge(context.Attributes, "data-val-required", RequiredMessage);
            Merge(context.Attributes, "data-val-pdffiles", InvalidFormatMessage);
            Merge(context.Attributes, "data-val-pdffiles-min", MinCount.ToString());
            Merge(context.Attributes, "data-val-pdffiles-max", MaxCount.ToString());
        }

        private static void Merge(IDictionary<string, string> attrs, string key, string value)
        {
            if (!attrs.ContainsKey(key)) attrs.Add(key, value);
        }
    }
}
