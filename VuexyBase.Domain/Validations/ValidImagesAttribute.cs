using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;

namespace VuexyBase.Domain.Validations
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public sealed class ValidImagesAttribute : ValidationAttribute, IClientModelValidator
    {
        // Base defaults
        private static readonly string[] DefaultExts =
        {
                "png", "jpg", "jpeg", "webp", "avif", "heif", "heic", "tif", "tiff", "bmp"
            };

        // Pre-normalized defaults so the property can have a safe initializer
        private static readonly string[] DefaultExtsNormalized =
            DefaultExts.Select(NormalizeExt).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();

        // Always non-null thanks to the initializer; ctors overwrite it.
        public string[] AllowedExtensions { get; private set; } = DefaultExtsNormalized;

        public int MinCount { get; }
        public int MaxCount { get; }

        public string? OldItemsProperty { get; set; }
        public string? DeletedItemsProperty { get; set; }

        private readonly string _allowedListForMsg;

        // ---------- Constructors ----------
        public ValidImagesAttribute(int minCount, int maxCount, params string[]? allowedExtensions)
        {
            if (minCount < 0) throw new ArgumentOutOfRangeException(nameof(minCount));
            if (maxCount < 0) throw new ArgumentOutOfRangeException(nameof(maxCount));
            if (maxCount < minCount) throw new ArgumentException("maxCount cannot be less than minCount.");

            MinCount = minCount;
            MaxCount = maxCount;

            var exts = (allowedExtensions == null || allowedExtensions.Length == 0)
                ? DefaultExtsNormalized
                : allowedExtensions.Select(NormalizeExt)
                                   .Where(e => !string.IsNullOrWhiteSpace(e))
                                   .Distinct(StringComparer.OrdinalIgnoreCase)
                                   .ToArray();

            AllowedExtensions = exts;
            _allowedListForMsg = string.Join(", ", AllowedExtensions.Select(e => e.TrimStart('.').ToLowerInvariant()));
        }

        // No-args -> unlimited counts + default extensions
        public ValidImagesAttribute() : this(0, int.MaxValue, (string[]?)null) { }

        // Only extensions provided; counts unlimited
        public ValidImagesAttribute(params string[] allowedExtensions)
            : this(0, int.MaxValue, allowedExtensions) { }

        // ---------- Validation ----------
        protected override ValidationResult? IsValid(object? value, ValidationContext ctx)
        {
            var files = GetFiles(value);
            int newCount = files.Count;

            // Guard: never rely on null
            var exts = (AllowedExtensions?.Length > 0 ? AllowedExtensions : DefaultExtsNormalized);

            foreach (var f in files)
            {
                if (f == null || f.Length == 0) continue;
                var ext = NormalizeExt(Path.GetExtension(f.FileName));
                if (!exts.Contains(ext, StringComparer.OrdinalIgnoreCase))
                    return new ValidationResult(GetExtMessage(exts));
            }

            int oldCount = ResolveCountFromSibling(ctx, OldItemsProperty);
            int delCount = ResolveCountFromSibling(ctx, DeletedItemsProperty);
            int finalTotal = Math.Max(0, oldCount - delCount) + newCount;

            if (finalTotal < MinCount) return new ValidationResult(GetMinMessage());
            if (finalTotal > MaxCount) return new ValidationResult(GetMaxMessage());

            return ValidationResult.Success;
        }

        // ---------- Client-side attributes ----------
        public void AddValidation(ClientModelValidationContext context)
        {
            var exts = (AllowedExtensions?.Length > 0 ? AllowedExtensions : DefaultExtsNormalized);

            Merge(context, "data-val", "true");
            Merge(context, "data-val-fileext", GetExtMessage(exts));
            Merge(context, "data-val-fileext-allowed", string.Join(",", exts.Select(e => e.TrimStart('.'))));
            
            // Set accept attribute for file input to filter file types in file picker
            // Use only specific extensions and MIME types - no wildcards
            var acceptValue = string.Join(",", exts.Select(e => 
            {
                var ext = e.TrimStart('.').ToLowerInvariant();
                return $".{ext},image/{ext}";
            }));
            
            Merge(context, "accept", acceptValue);

            Merge(context, "data-val-filesum", GetMaxMessage());
            Merge(context, "data-val-filesum-min", MinCount.ToString(CultureInfo.InvariantCulture));
            Merge(context, "data-val-filesum-max", MaxCount.ToString(CultureInfo.InvariantCulture));

            if (!string.IsNullOrWhiteSpace(OldItemsProperty))
                Merge(context, "data-val-filesum-old", OldItemsProperty!);
            if (!string.IsNullOrWhiteSpace(DeletedItemsProperty))
                Merge(context, "data-val-filesum-deleted", DeletedItemsProperty!);
        }

        private static void Merge(ClientModelValidationContext ctx, string key, string value)
        {
            if (!ctx.Attributes.ContainsKey(key))
                ctx.Attributes.Add(key, value);
        }

        // ---------- Helpers ----------
        private static string NormalizeExt(string ext)
        {
            if (string.IsNullOrWhiteSpace(ext)) return string.Empty;
            ext = ext.Trim();
            if (!ext.StartsWith(".")) ext = "." + ext;
            return ext.ToLowerInvariant();
        }

        private static List<IFormFile> GetFiles(object? value)
        {
            if (value is null) return new List<IFormFile>();
            if (value is IFormFile single) return new List<IFormFile> { single };
            if (value is IEnumerable<IFormFile> many) return many?.ToList() ?? new List<IFormFile>();
            if (value is IFormFileCollection coll) return coll.ToList();
            return new List<IFormFile>();
        }

        private static int ResolveCountFromSibling(ValidationContext ctx, string? propName)
        {
            if (string.IsNullOrWhiteSpace(propName)) return 0;

            var pi = ctx.ObjectInstance.GetType().GetProperty(
                propName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

            if (pi == null) return 0;

            var val = pi.GetValue(ctx.ObjectInstance);
            return ResolveCount(val);
        }

        private static int ResolveCount(object? val)
        {
            if (val is null) return 0;

            switch (val)
            {
                case int i: return Math.Max(0, i);
                case long l: return (int)Math.Max(0, l);
                case IEnumerable<object> eo: return eo.Count();
                case System.Collections.IEnumerable e when val is not string:
                    int c = 0; foreach (var _ in e) c++; return c;
                case string s:
                    s = s.Trim();
                    if (string.IsNullOrEmpty(s)) return 0;
                    if (int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var n)) return Math.Max(0, n);
                    s = s.Trim('[', ']');
                    var parts = s.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
                    return parts.Length;
                default:
                    return 0;
            }
        }

        // ---------- Messages / localization ----------
        private static bool IsArabic =>
            System.Threading.Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName
                .Equals("ar", StringComparison.OrdinalIgnoreCase);

        private string GetMinMessage()
            => IsArabic
                ? (MinCount == 1 ? "يجب ألا يقل إجمالي عدد الصور عن صورة واحدة." : $"يجب ألا يقل إجمالي عدد الصور عن {MinCount}.")
                : (MinCount == 1 ? "Total images must be at least 1." : $"Total images must be at least {MinCount}.");

        private string GetMaxMessage()
            => IsArabic
                ? $"إجمالي عدد الصور يجب ألا يزيد عن {MaxCount}."
                : $"Total images must not exceed {MaxCount}.";

        private string GetExtMessage(IEnumerable<string> exts)
        {
            var list = string.Join(", ", exts.Select(e => e.TrimStart('.').ToLowerInvariant()));
            return IsArabic ? $"الأنواع المسموحة: {list}." : $"Only these file types are allowed: {list}.";
        }
    }


    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public sealed class RequireAttribute : ValidationAttribute, IClientModelValidator
    {
        public string ArabicMessage { get; }
        public string? EnglishMessage { get; }

        public RequireAttribute(string arabicMessage)
        {
            ArabicMessage = string.IsNullOrWhiteSpace(arabicMessage)
                ? "هذا الحقل مطلوب"
                : arabicMessage.Trim();
        }

        public RequireAttribute(string arabicMessage, string englishMessage)
            : this(arabicMessage)
        {
            EnglishMessage = string.IsNullOrWhiteSpace(englishMessage)
                ? null
                : englishMessage.Trim();
        }

        private string ResolveMessage() =>
            LanguageHelper.IsArabic
                ? (ArabicMessage ?? "هذا الحقل مطلوب")
                : (EnglishMessage ?? "This field is required.");

        protected override ValidationResult? IsValid(object? value, ValidationContext _)
        {
            if (IsEmpty(value))
                return new ValidationResult(ResolveMessage());
            return ValidationResult.Success;
        }

        public void AddValidation(ClientModelValidationContext context)
        {
            Merge(context.Attributes, "data-val", "true");
            Merge(context.Attributes, "data-val-required", ResolveMessage());
        }

        private static void Merge(IDictionary<string, string> attrs, string key, string value)
        {
            if (!attrs.ContainsKey(key)) attrs.Add(key, value);
        }

        private static bool IsEmpty(object? value)
        {
            if (value is null) return true;

            if (value is string s)
                return string.IsNullOrWhiteSpace(s);

            if (value is IFormFile f)
                return f.Length == 0;

            if (value is System.Collections.IEnumerable e && value is not string)
            {
                // Try fast path for ICollection
                if (value is System.Collections.ICollection c) return c.Count == 0;

                var enumerator = e.GetEnumerator();
                try { return !enumerator.MoveNext(); }
                finally { (enumerator as IDisposable)?.Dispose(); }
            }

            // For non-null value types (int, DateTime, etc.) we consider them present.
            return false;
        }
    }

    // ===================== Saudi National ID (رقم الهوية) =====================
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public sealed class ValidSaudiNationalIdAttribute : ValidationAttribute, IClientModelValidator
    {
        public bool IsRequired { get; }

        private string? _requiredMessage;
        private string? _invalidMessage;

        public string RequiredMessage
        {
            get => _requiredMessage ?? (LanguageHelper.IsArabic ? "يرجى إدخال رقم الهوية." : "Please enter the national ID.");
            set => _requiredMessage = value;
        }

        public string InvalidMessage
        {
            get => _invalidMessage ?? (LanguageHelper.IsArabic
                        ? "رقم الهوية غير صحيح. يجب أن يكون 10 أرقام ويبدأ بـ 1 أو 2."
                        : "Invalid national ID. It must be 10 digits and start with 1 or 2.");
            set => _invalidMessage = value;
        }

        // Basic client format: 10 digits, starts with 1 or 2 (Luhn checked on server)
        public const string ClientPattern = @"^[12]\d{9}$";

        public ValidSaudiNationalIdAttribute() : this("yes") { }
        public ValidSaudiNationalIdAttribute(string required)
        {
            IsRequired = !string.Equals(required, "n", StringComparison.OrdinalIgnoreCase);
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext _)
        {
            var s = value?.ToString()?.Trim();

            if (string.IsNullOrEmpty(s))
                return IsRequired ? new ValidationResult(RequiredMessage) : ValidationResult.Success;

            // format quick check
            if (!System.Text.RegularExpressions.Regex.IsMatch(s, ClientPattern))
                return new ValidationResult(InvalidMessage);

            // Luhn check
            if (!LuhnIsValid(s))
                return new ValidationResult(InvalidMessage);

            return ValidationResult.Success;
        }

        private static bool LuhnIsValid(string digits)
        {
            int sum = 0; bool dbl = false;
            for (int i = digits.Length - 1; i >= 0; i--)
            {
                int d = digits[i] - '0';
                if (dbl) { d *= 2; if (d > 9) d -= 9; }
                sum += d;
                dbl = !dbl;
            }
            return sum % 10 == 0;
        }

        public void AddValidation(ClientModelValidationContext context)
        {
            Merge(context.Attributes, "data-val", "true");
            if (IsRequired) Merge(context.Attributes, "data-val-required", RequiredMessage);

            // Basic client format (server also checks Luhn)
            Merge(context.Attributes, "data-val-regex", InvalidMessage);
            Merge(context.Attributes, "data-val-regex-pattern", ClientPattern);

            // Custom key (optional if you later wire a JS adapter)
            Merge(context.Attributes, "data-val-saudinationalid", InvalidMessage);
        }

        private static void Merge(IDictionary<string, string> attrs, string key, string value)
        {
            if (!attrs.ContainsKey(key)) attrs.Add(key, value);
        }
    }

    // ===================== Saudi Commercial Registration (السجل التجاري) =====================
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public sealed class ValidSaudiCommercialRegistrationAttribute : ValidationAttribute, IClientModelValidator
    {
        public bool IsRequired { get; }

        private string? _requiredMessage;
        private string? _invalidMessage;

        public string RequiredMessage
        {
            get => _requiredMessage ?? (LanguageHelper.IsArabic ? "يرجى إدخال السجل التجاري." : "Please enter the commercial registration number.");
            set => _requiredMessage = value;
        }

        public string InvalidMessage
        {
            get => _invalidMessage ?? (LanguageHelper.IsArabic
                        ? "السجل التجاري غير صحيح. يجب أن يكون 10 أرقام ويمر بفحص التحقق."
                        : "Invalid commercial registration number. It must be 10 digits and pass checksum.");
            set => _invalidMessage = value;
        }

        // Client: only basic 10 digits (checksum on server)
        public const string ClientPattern = @"^\d{10}$";

        public ValidSaudiCommercialRegistrationAttribute() : this("yes") { }
        public ValidSaudiCommercialRegistrationAttribute(string required)
        {
            IsRequired = !string.Equals(required, "n", StringComparison.OrdinalIgnoreCase);
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext _)
        {
            var s = value?.ToString()?.Trim();

            if (string.IsNullOrEmpty(s))
                return IsRequired ? new ValidationResult(RequiredMessage) : ValidationResult.Success;

            if (!System.Text.RegularExpressions.Regex.IsMatch(s, ClientPattern))
                return new ValidationResult(InvalidMessage);

            if (!CrChecksumValid(s))
                return new ValidationResult(InvalidMessage);

            return ValidationResult.Success;
        }

        // Common KSA CR checksum (weights 1,3,7,9,1,3,7,9,1; last digit is check)
        private static bool CrChecksumValid(string s)
        {
            int[] w = { 1, 3, 7, 9, 1, 3, 7, 9, 1 };
            int sum = 0;
            for (int i = 0; i < 9; i++)
                sum += (s[i] - '0') * w[i];

            int check = (10 - (sum % 10)) % 10;
            return check == (s[9] - '0');
        }

        public void AddValidation(ClientModelValidationContext context)
        {
            Merge(context.Attributes, "data-val", "true");
            if (IsRequired) Merge(context.Attributes, "data-val-required", RequiredMessage);

            Merge(context.Attributes, "data-val-regex", InvalidMessage);
            Merge(context.Attributes, "data-val-regex-pattern", ClientPattern);

            // Custom key for future JS adapter (optional)
            Merge(context.Attributes, "data-val-saudicr", InvalidMessage);
        }

        private static void Merge(IDictionary<string, string> attrs, string key, string value)
        {
            if (!attrs.ContainsKey(key)) attrs.Add(key, value);
        }
    }

    // ===================== Valid Link (http/https or domain) =====================
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public sealed class ValidLinkAttribute : ValidationAttribute, IClientModelValidator
    {
        public bool IsRequired { get; }

        private string? _requiredMessage;
        private string? _invalidMessage;

        public string RequiredMessage
        {
            get => _requiredMessage ?? (LanguageHelper.IsArabic ? "يرجى إدخال الرابط." : "Please enter the link.");
            set => _requiredMessage = value;
        }

        public string InvalidMessage
        {
            get => _invalidMessage ?? (LanguageHelper.IsArabic ? "الرابط غير صالح. يجب أن يكون رابط صحيح أو نطاق صالح." : "Invalid link. Must be a valid URL or domain.");
            set => _invalidMessage = value;
        }

        // Client-side regex pattern for validation
        public static string ClientPattern => @"^(https?:\/\/)?([\da-z\.-]+)\.([a-z\.]{2,6})([\/\w \.-]*)*\/?$";

        public ValidLinkAttribute() : this("yes") { }
        public ValidLinkAttribute(string required)
        {
            IsRequired = !string.Equals(required, "n", StringComparison.OrdinalIgnoreCase);
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext _)
        {
            var s = value?.ToString()?.Trim();

            if (string.IsNullOrEmpty(s))
                return IsRequired ? new ValidationResult(RequiredMessage) : ValidationResult.Success;

            // Check if it's a valid URL with protocol
            if (Uri.TryCreate(s, UriKind.Absolute, out var uri))
            {
                // If it has a scheme, it must be http or https
                if (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
                    return ValidationResult.Success;
                else
                    return new ValidationResult(InvalidMessage);
            }

            // Check if it's a valid domain (without protocol)
            if (IsValidDomain(s))
                return ValidationResult.Success;

            return new ValidationResult(InvalidMessage);
        }

        private static bool IsValidDomain(string input)
        {
            // Basic domain validation: contains at least one dot and valid characters
            if (string.IsNullOrWhiteSpace(input)) return false;

            // Remove www. prefix for validation
            var domain = input.StartsWith("www.", StringComparison.OrdinalIgnoreCase) 
                ? input.Substring(4) 
                : input;

            // Must contain at least one dot
            if (!domain.Contains('.')) return false;

            // Split by dots
            var parts = domain.Split('.');
            if (parts.Length < 2) return false;

            // Each part should be valid
            foreach (var part in parts)
            {
                if (string.IsNullOrWhiteSpace(part)) return false;
                if (part.Length > 63) return false; // RFC limit
                
                // Check for valid characters (alphanumeric and hyphens, but not start/end with hyphen)
                if (!Regex.IsMatch(part, @"^[a-zA-Z0-9]([a-zA-Z0-9-]*[a-zA-Z0-9])?$"))
                    return false;
            }

            // Last part (TLD) should be at least 2 characters
            if (parts[parts.Length - 1].Length < 2) return false;

            return true;
        }

        public void AddValidation(ClientModelValidationContext context)
        {
            Merge(context.Attributes, "data-val", "true");
            if (IsRequired) Merge(context.Attributes, "data-val-required", RequiredMessage);

            // Use custom regex pattern for flexible URL/domain validation
            Merge(context.Attributes, "data-val-regex", InvalidMessage);
            Merge(context.Attributes, "data-val-regex-pattern", ClientPattern);
        }

        private static void Merge(IDictionary<string, string> attrs, string key, string value)
        {
            if (!attrs.ContainsKey(key)) attrs.Add(key, value);
        }
    }

    // ===================== Saudi Tax Number (الرقم الضريبي) =====================
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public sealed class ValidTaxNumberAttribute : ValidationAttribute, IClientModelValidator
    {
        public bool IsRequired { get; }

        private string? _requiredMessage;
        private string? _invalidMessage;

        public string RequiredMessage
        {
            get => _requiredMessage ?? (LanguageHelper.IsArabic ? "يرجى إدخال الرقم الضريبي." : "Please enter the tax number.");
            set => _requiredMessage = value;
        }

        public string InvalidMessage
        {
            get => _invalidMessage ?? (LanguageHelper.IsArabic
                        ? "الرقم الضريبي غير صحيح. يجب أن يكون 10 أو 15 رقم."
                        : "Invalid tax number. It must be 10 or 15 digits.");
            set => _invalidMessage = value;
        }

        // Client-side regex pattern: 10 digits or 15 digits (10 + 5)
        public const string ClientPattern = @"^\d{10}(\d{5})?$";

        public ValidTaxNumberAttribute() : this("yes") { }
        public ValidTaxNumberAttribute(string required)
        {
            IsRequired = !string.Equals(required, "n", StringComparison.OrdinalIgnoreCase);
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext _)
        {
            var s = value?.ToString()?.Trim();

            if (string.IsNullOrEmpty(s))
                return IsRequired ? new ValidationResult(RequiredMessage) : ValidationResult.Success;

            // Format validation: 10 or 15 digits
            if (!System.Text.RegularExpressions.Regex.IsMatch(s, ClientPattern))
                return new ValidationResult(InvalidMessage);

            return ValidationResult.Success;
        }

        public void AddValidation(ClientModelValidationContext context)
        {
            Merge(context.Attributes, "data-val", "true");
            if (IsRequired) Merge(context.Attributes, "data-val-required", RequiredMessage);

            Merge(context.Attributes, "data-val-regex", InvalidMessage);
            Merge(context.Attributes, "data-val-regex-pattern", ClientPattern);

            // Custom key for future JS adapter (optional)
            Merge(context.Attributes, "data-val-taxnumber", InvalidMessage);
        }

        private static void Merge(IDictionary<string, string> attrs, string key, string value)
        {
            if (!attrs.ContainsKey(key)) attrs.Add(key, value);
        }
    }
}
