using Microsoft.AspNetCore.Mvc.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;
using VuexyBase.Domain.Validations;
using VuexyBase.Domain.Common.Attributes;

namespace VuexyBase.Infrastructure.Infrastructure.Validations
{
    public sealed class TextValidAttributeAdapter : AttributeAdapterBase<TextValidAttribute>
    {
        public TextValidAttributeAdapter(TextValidAttribute attribute, IStringLocalizer stringLocalizer)
            : base(attribute, stringLocalizer) { }

        public override void AddValidation(ClientModelValidationContext context)
        {
            MergeAttribute(context.Attributes, "data-val", "true");

            if (Attribute.Min.HasValue)
            {
                MergeAttribute(context.Attributes, "data-val-minlength", Attribute.GetMinErrorMessage());
                MergeAttribute(context.Attributes, "data-val-minlength-min", Attribute.Min.Value.ToString());
            }

            if (Attribute.Max.HasValue)
            {
                MergeAttribute(context.Attributes, "data-val-maxlength", Attribute.GetMaxErrorMessage());
                MergeAttribute(context.Attributes, "data-val-maxlength-max", Attribute.Max.Value.ToString());
            }
        }

        public override string GetErrorMessage(ModelValidationContextBase _)
            => Attribute.Max.HasValue ? Attribute.GetMaxErrorMessage() : Attribute.GetMinErrorMessage();

        private new void MergeAttribute(IDictionary<string, string> attrs, string key, string value)
        {
            if (!attrs.ContainsKey(key)) attrs.Add(key, value);
        }
    }

    public sealed class RequiredFileAttributeAdapter : AttributeAdapterBase<RequiredFileAttribute>
    {
        private readonly IStringLocalizer _localizer;

        public RequiredFileAttributeAdapter(RequiredFileAttribute attribute, IStringLocalizer stringLocalizer)
            : base(attribute, stringLocalizer)
        {
            _localizer = stringLocalizer;
        }

        public override void AddValidation(ClientModelValidationContext context)
        {
            if (context == null) throw new ArgumentNullException(nameof(context));

            var attribute = (RequiredFileAttribute)Attribute;
            var fieldName = context.ModelMetadata.GetDisplayName();

            MergeAttribute(context.Attributes, "data-val", "true");

            // القاعدة 1: "مطلوب" (filerequired)
            if (attribute.IsRequired)
            {
                MergeAttribute(context.Attributes, "data-val-filerequired", _localizer["Required", fieldName]);
            }

            // القاعدة 2: "الامتداد" (fileextension)
            var extensions = string.Join(",", attribute.AllowedExtensions);
            var extensionsDisplay = string.Join(", ", attribute.AllowedExtensions);
            MergeAttribute(context.Attributes, "data-val-fileextension", _localizer["InvalidFileExtension", extensionsDisplay]);
            MergeAttribute(context.Attributes, "data-val-fileextension-types", extensions);

            // القاعدة 3: "الحجم" (filesize)
            MergeAttribute(context.Attributes, "data-val-filesize", _localizer["FileSizeTooLarge", "5 MB"]);
            MergeAttribute(context.Attributes, "data-val-filesize-max", attribute.MaxFileSize.ToString());
        }

        public override string GetErrorMessage(ModelValidationContextBase validationContext)
        {
            if (validationContext == null) throw new ArgumentNullException(nameof(validationContext));
            return _localizer[Attribute.ErrorMessage ?? "InvalidFile"];
        }

        private new void MergeAttribute(IDictionary<string, string> attrs, string key, string value)
        {
            if (!attrs.ContainsKey(key)) attrs.Add(key, value);
        }
    }

    public sealed class ValidImagesAttributeAdapter : AttributeAdapterBase<ValidImagesAttribute>
    {
        public ValidImagesAttributeAdapter(ValidImagesAttribute attribute, IStringLocalizer? stringLocalizer)
            : base(attribute, stringLocalizer) { }

        public override void AddValidation(ClientModelValidationContext context)
        {
            MergeAttribute(context.Attributes, "data-val", "true");

            // Use the attribute's own AddValidation method
            Attribute.AddValidation(context);
        }

        public override string GetErrorMessage(ModelValidationContextBase _)
            => "Invalid file format or count";

        private new void MergeAttribute(IDictionary<string, string> attrs, string key, string value)
        {
            if (!attrs.ContainsKey(key)) attrs.Add(key, value);
        }
    }

    public sealed class ValidationAttributeAdapterProvider : IValidationAttributeAdapterProvider
    {
        private readonly Microsoft.AspNetCore.Mvc.DataAnnotations.ValidationAttributeAdapterProvider _base = new();

        public IAttributeAdapter GetAttributeAdapter(ValidationAttribute attribute, IStringLocalizer? stringLocalizer)
        {
            if (attribute is TextValidAttribute tv) return new TextValidAttributeAdapter(tv, stringLocalizer ?? throw new ArgumentNullException(nameof(stringLocalizer)));
            if (attribute is ValidImagesAttribute vi) return new ValidImagesAttributeAdapter(vi, stringLocalizer);
            if (attribute is RequiredFileAttribute rf) 
            {
                return new RequiredFileAttributeAdapter(rf, stringLocalizer ?? throw new ArgumentNullException(nameof(stringLocalizer)));
            }

            return _base.GetAttributeAdapter(attribute, stringLocalizer);
        }
    }
}
