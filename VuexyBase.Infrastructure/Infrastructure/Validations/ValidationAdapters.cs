using Microsoft.AspNetCore.Mvc.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;
using VuexyBase.Domain.Validations;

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

        private void MergeAttribute(IDictionary<string, string> attrs, string key, string value)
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

        private void MergeAttribute(IDictionary<string, string> attrs, string key, string value)
        {
            if (!attrs.ContainsKey(key)) attrs.Add(key, value);
        }
    }

    public sealed class ValidationAttributeAdapterProvider : IValidationAttributeAdapterProvider
    {
        private readonly Microsoft.AspNetCore.Mvc.DataAnnotations.ValidationAttributeAdapterProvider _base = new();

        public IAttributeAdapter GetAttributeAdapter(ValidationAttribute attribute, IStringLocalizer? stringLocalizer)
        {
            if (attribute is TextValidAttribute tv) return new TextValidAttributeAdapter(tv, stringLocalizer);
            if (attribute is ValidImagesAttribute vi) return new ValidImagesAttributeAdapter(vi, stringLocalizer);

            return _base.GetAttributeAdapter(attribute, stringLocalizer);
        }
    }
}
