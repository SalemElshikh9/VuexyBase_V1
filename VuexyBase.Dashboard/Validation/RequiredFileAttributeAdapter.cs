using Microsoft.AspNetCore.Mvc.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;
using VuexyBase.Domain.Common.Attributes;

namespace VuexyBase.Dashboard.Validation
{
    public class RequiredFileAttributeAdapter : AttributeAdapterBase<RequiredFileAttribute>
    {
        // ✅ نحتاج IStringLocalizer هنا
        private readonly IStringLocalizer _localizer;

        public RequiredFileAttributeAdapter(RequiredFileAttribute attribute, IStringLocalizer stringLocalizer)
            : base(attribute, stringLocalizer)
        {
            _localizer = stringLocalizer; // ✅ احفظه للاستخدام
        }

        public override void AddValidation(ClientModelValidationContext context)
        {
            if (context == null) throw new ArgumentNullException(nameof(context));

            // ✅キャスト (Cast) للـ Attribute الخاص بنا للوصول للـ Properties الجديدة
            var attribute = (RequiredFileAttribute)Attribute;
            var fieldName = context.ModelMetadata.GetDisplayName();

            MergeAttribute(context.Attributes, "data-val", "true");

            // --- القاعدة 1: التحقق من "مطلوب" (filerequired) ---
            if (attribute.IsRequired)
            {
                MergeAttribute(context.Attributes, "data-val-filerequired", _localizer["Required", fieldName]);
            }

            // --- القاعدة 2: التحقق من "الامتداد" (fileextension) ---
            var extensions = string.Join(",", attribute.AllowedExtensions);
            var extensionsDisplay = string.Join(", ", attribute.AllowedExtensions);
            MergeAttribute(context.Attributes, "data-val-fileextension", _localizer["InvalidFileExtension", extensionsDisplay]);
            MergeAttribute(context.Attributes, "data-val-fileextension-types", extensions); // بارامتر الامتدادات

            // --- القاعدة 3: التحقق من "الحجم" (filesize) ---
            MergeAttribute(context.Attributes, "data-val-filesize", _localizer["FileSizeTooLarge", "5 MB"]);
            MergeAttribute(context.Attributes, "data-val-filesize-max", attribute.MaxFileSize.ToString()); // بارامتر الحجم

        }

        public override string GetErrorMessage(ModelValidationContextBase validationContext)
        {
            if (validationContext == null) throw new ArgumentNullException(nameof(validationContext)); //

            // سنرجع رسالة خطأ "عامة" من ملف الترجمة كاحتياط
            // (هذه هي الرسالة التي وضعتها في [RequiredFileAttribute])
            return _localizer[Attribute.ErrorMessage ?? "InvalidFile"];
        }
    }
}