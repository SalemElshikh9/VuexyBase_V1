using Microsoft.AspNetCore.Mvc.DataAnnotations;
using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;
using VuexyBase.Domain.Common.Attributes;

namespace VuexyBase.Dashboard.Validation
{
    public class CustomValidationAttributeAdapterProvider : IValidationAttributeAdapterProvider
    {
        private readonly IValidationAttributeAdapterProvider _baseProvider = new ValidationAttributeAdapterProvider();

        public IAttributeAdapter GetAttributeAdapter(ValidationAttribute attribute, IStringLocalizer stringLocalizer)
        {
            // ✅ --- بداية الكود الصحيح ---
            // 1. افحص إذا كان الـ Attribute هو النوع المخصص الذي نريده
            if (attribute is RequiredFileAttribute requiredFileAttribute)
            {
                // 2. إذا كان كذلك، أرجع الـ Adapter المخصص له
                return new RequiredFileAttributeAdapter(requiredFileAttribute, stringLocalizer);
            }
            // ✅ --- نهاية الكود الصحيح ---


            // 3. لأي Attribute آخر (مثل [Required] العادي)، استخدم الافتراضي
            return _baseProvider.GetAttributeAdapter(attribute, stringLocalizer);
        }
    }
}