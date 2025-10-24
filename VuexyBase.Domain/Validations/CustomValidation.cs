using VuexyBase.Domain.Validations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;

namespace VuexyBase.Domain.Validations
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public sealed class ValidSaudiPhoneAttribute : ValidationAttribute
    {
        private string? _requiredMessage;
        private string? _invalidFormatMessage;

        /// <summary>Whether the field is required (default true unless constructor says otherwise).</summary>
        public bool IsRequired { get; }

        /// <summary>If true, only local format (5XXXXXXXX or 05XXXXXXXX) is accepted.</summary>
        public bool LocalOnly { get; }

        /// <summary>Localized "required" message (overridable).</summary>
        public string RequiredMessage
        {
            get => _requiredMessage ?? (LanguageHelper.IsArabic ? "يرجى إدخال رقم الجوال." : "Please enter the mobile number.");
            set => _requiredMessage = value;
        }

        /// <summary>Localized "invalid format" message (overridable).</summary>
        public string InvalidFormatMessage
        {
            get
            {
                if (_invalidFormatMessage != null) return _invalidFormatMessage;

                return LocalOnly
                    ? (LanguageHelper.IsArabic
                        ? "رقم الجوال غير صحيح. الصيغ المقبولة: 5XXXXXXXX أو 05XXXXXXXX."
                        : "Invalid mobile number. Accepted: 5XXXXXXXX or 05XXXXXXXX.")
                    : (LanguageHelper.IsArabic
                        ? "رقم الجوال غير صحيح. الصيغ المقبولة: 5XXXXXXXX أو 05XXXXXXXX أو +9665XXXXXXXX."
                        : "Invalid mobile number. Accepted: 5XXXXXXXX, 05XXXXXXXX, or +9665XXXXXXXX.");
            }
            set => _invalidFormatMessage = value;
        }

        /// <summary>Client-side regex pattern matching the current mode (no slashes, includes ^$).</summary>
        public string ClientPattern => LocalOnly
            ? @"^(?:0?5\d{8})$"                // 5XXXXXXXX or 05XXXXXXXX
            : @"^(?:0?5\d{8}|\+9665\d{8})$";   // local or +9665XXXXXXXX

        // -------- Constructors --------

        /// <summary>Default: required, accepts local or international.</summary>
        public ValidSaudiPhoneAttribute() : this(required: "yes") { }

        /// <summary>Toggle required (yes/no/n/false/0) and still accept local or international.</summary>
        public ValidSaudiPhoneAttribute(string required)
        {
            IsRequired = !IsFalseToken(required);
            LocalOnly = false;
        }

        /// <summary>Local-only mode (int presence denotes local-only). Required by default.</summary>
        public ValidSaudiPhoneAttribute(int _) : this(_, "yes") { }

        /// <summary>Local-only mode + toggle required.</summary>
        public ValidSaudiPhoneAttribute(int _, string required)
        {
            LocalOnly = true; // the int parameter enables local-only mode per your spec
            IsRequired = !IsFalseToken(required);
        }

        // -------- Server-side validation --------

        protected override ValidationResult? IsValid(object? value, ValidationContext _)
        {
            var s = value?.ToString()?.Trim();

            if (string.IsNullOrEmpty(s))
                return IsRequired ? new ValidationResult(RequiredMessage) : ValidationResult.Success;

            // Server-side regex mirrors the client one
            var pattern = ClientPattern;
            var rx = new Regex(pattern, RegexOptions.Compiled | RegexOptions.CultureInvariant);

            return rx.IsMatch(s) ? ValidationResult.Success
                                 : new ValidationResult(InvalidFormatMessage);
        }

        // Helpers
        private static bool IsFalseToken(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) return false;
            var t = s.Trim();
            return t.Equals("no", StringComparison.OrdinalIgnoreCase)
                || t.Equals("n", StringComparison.OrdinalIgnoreCase)
                || t.Equals("false", StringComparison.OrdinalIgnoreCase)
                || t.Equals("0", StringComparison.OrdinalIgnoreCase);
        }
    }

    public class ValidEmailAttribute : ValidationAttribute
    {
        private string? _requiredMessage;
        private string? _invalidEmailMessage;
        public string RequiredMessage
        {
            get => _requiredMessage ?? (LanguageHelper.IsArabic ? "يرجى إدخال البريد الإلكتروني." : "Please enter the email address.");
            set => _requiredMessage = value;
        }
        public string InvalidEmailMessage
        {
            get => _invalidEmailMessage ?? (LanguageHelper.IsArabic ? "البريد الإلكتروني غير صالح." : "Invalid email address.");
            set => _invalidEmailMessage = value;
        }

        public bool IsRequired { get; }

        // Requires domain dot + TLD (>= 2 letters)
        private const string Pattern = @"^[A-Za-z0-9._%+\-']+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$";
        private static readonly Regex Rx = new Regex(Pattern, RegexOptions.Compiled | RegexOptions.CultureInvariant);

        public static string ClientPattern => Pattern;

        public ValidEmailAttribute() : this("yes") { }

        public ValidEmailAttribute(string required)
        {
            IsRequired = !string.Equals(required, "n", System.StringComparison.OrdinalIgnoreCase);
        }

        protected override ValidationResult IsValid(object value, ValidationContext _)
        {
            var s = value?.ToString()?.Trim();

            if (string.IsNullOrEmpty(s))
                return IsRequired ? new ValidationResult(RequiredMessage) : ValidationResult.Success;

            return Rx.IsMatch(s) ? ValidationResult.Success
                                 : new ValidationResult(InvalidEmailMessage);
        }
    }

    public class TextValidAttribute : ValidationAttribute
    {
        public int? Min { get; }
        public int? Max { get; }

        public TextValidAttribute(int min, int max)
        {
            if (min < 0) throw new ArgumentOutOfRangeException(nameof(min));
            if (max < 0) throw new ArgumentOutOfRangeException(nameof(max));
            if (min > max) throw new ArgumentException("min cannot be greater than max.");
            Min = min; Max = max;
        }

        // One-argument ctor = max-only
        public TextValidAttribute(int max)
        {
            if (max < 0) throw new ArgumentOutOfRangeException(nameof(max));
            Max = max;
        }

        protected override ValidationResult IsValid(object value, ValidationContext _)
        {
            var s = value?.ToString();

            // ✅ NOT required: empty or whitespace passes
            if (string.IsNullOrWhiteSpace(s))
                return ValidationResult.Success;

            var len = s.Trim().Length;

            if (Min.HasValue && len < Min.Value)
                return new ValidationResult(GetMinErrorMessage());

            if (Max.HasValue && len > Max.Value)
                return new ValidationResult(GetMaxErrorMessage());

            return ValidationResult.Success;
        }

        public string GetMinErrorMessage()
        {
            if (!Min.HasValue) return string.Empty;
            return LanguageHelper.IsArabic
                ? $"النص لا يمكن ان يكون اقل من {Min.Value} احرف"
                : $"Text cannot be less than {Min.Value} characters.";
        }

        public string GetMaxErrorMessage()
        {
            if (!Max.HasValue) return string.Empty;
            return LanguageHelper.IsArabic
                ? $"النص لا يمكن ان يكون اكثر من {Max.Value} حرف"
                : $"Text cannot be more than {Max.Value} characters.";
        }
    }

    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public sealed class ValidNumberAttribute : ValidationAttribute, IClientModelValidator
    {
        public double? Min { get; }
        public double? Max { get; }

        public string? MinMessage { get; }
        public string? MaxMessage { get; }
        public string? DigitsMessage { get; set; }

        public bool AllowSign { get; set; } = false;
        public bool AllowDecimal { get; set; } = false;

        private static readonly Regex DigitsOnly = new(@"^\d+$", RegexOptions.Compiled);
        private static readonly Regex SignedInt = new(@"^[+-]?\d+$", RegexOptions.Compiled);
        private static readonly Regex SignedDecimal = new(@"^[+-]?\d+(\.\d+)?$", RegexOptions.Compiled);

        public ValidNumberAttribute() { }
        public ValidNumberAttribute(int max) { Max = max; }
        public ValidNumberAttribute(int max, string maxMessage) { Max = max; MaxMessage = maxMessage; }
        public ValidNumberAttribute(int min, int max) { Min = min; Max = max; }
        public ValidNumberAttribute(int min, string minMessage, int max, string maxMessage)
        { Min = min; Max = max; MinMessage = minMessage; MaxMessage = maxMessage; }

        protected override ValidationResult? IsValid(object? value, ValidationContext _)
        {
            if (value is null) return ValidationResult.Success;
            var s = Convert.ToString(value, CultureInfo.InvariantCulture)?.Trim();
            if (string.IsNullOrEmpty(s)) return ValidationResult.Success;

            s = NormalizeArabicDigitsAndSeparator(s);

            bool ok =
                AllowDecimal
                    ? SignedDecimal.IsMatch(s) || (!AllowSign && Regex.IsMatch(s, @"^\d+(\.\d+)?$"))
                    : (AllowSign ? SignedInt.IsMatch(s) : DigitsOnly.IsMatch(s));

            if (!ok)
                return new ValidationResult(GetDigitsMessage());

            // parse as double (invariant, dot decimal)
            if (!double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var num))
                return new ValidationResult(GetDigitsMessage());

            if (Min.HasValue && num < Min.Value)
                return new ValidationResult(GetMinValidationMessage());

            if (Max.HasValue && num > Max.Value)
                return new ValidationResult(GetMaxValidationMessage());

            return ValidationResult.Success;
        }

        public void AddValidation(ClientModelValidationContext context)
        {
            Merge(context, "data-val", "true");

            // Use built-in unobtrusive rules where possible; for decimal/sign we emit regex
            if (AllowDecimal || AllowSign)
            {
                Merge(context, "data-val-regex", GetDigitsMessage());
                Merge(context, "data-val-regex-pattern", AllowDecimal ? @"^[+-]?\d+(\.\d+)?$" : @"^[+-]?\d+$");
            }
            else
            {
                Merge(context, "data-val-digits", GetDigitsMessage());
            }

            if (Min.HasValue || Max.HasValue)
            {
                var min = (Min ?? double.MinValue).ToString(CultureInfo.InvariantCulture);
                var max = (Max ?? double.MaxValue).ToString(CultureInfo.InvariantCulture);

                var combinedMsg = GetRangeValidationMessage();

                Merge(context, "data-val-range", combinedMsg);
                Merge(context, "data-val-range-min", min);
                Merge(context, "data-val-range-max", max);
            }
        }

        private static void Merge(ClientModelValidationContext ctx, string key, string value)
        {
            if (!ctx.Attributes.ContainsKey(key))
                ctx.Attributes.Add(key, value);
        }

        // Normalizes: Arabic/Indic digits, Arabic decimal separator (U+066B) and comma => dot
        private static string NormalizeArabicDigitsAndSeparator(string input)
        {
            var chars = input.ToCharArray();
            for (int i = 0; i < chars.Length; i++)
            {
                char c = chars[i];
                if (c >= '٠' && c <= '٩') chars[i] = (char)('0' + (c - '٠'));
                else if (c >= '۰' && c <= '۹') chars[i] = (char)('0' + (c - '۰'));
                else if (c == '٫' || c == ',') chars[i] = '.'; // Arabic decimal or comma -> dot
            }
            return new string(chars);
        }

        public string GetDigitsMessage()
        {
            if (!string.IsNullOrWhiteSpace(DigitsMessage)) return DigitsMessage!;
            return LanguageHelper.IsArabic ? "مسموح فقط بالأرقام الصحيحة" : "Only valid numbers are allowed.";
        }

        public string GetMinValidationMessage()
        {
            if (Min.HasValue)
            {
                if (!string.IsNullOrWhiteSpace(MinMessage)) return MinMessage!;
                return LanguageHelper.IsArabic ? $"القيمة لا يمكن أن تكون أقل من {Min.Value}" : $"Value cannot be less than {Min.Value}";
            }
            return string.Empty;
        }

        public string GetMaxValidationMessage()
        {
            if (Max.HasValue)
            {
                if (!string.IsNullOrWhiteSpace(MaxMessage)) return MaxMessage!;
                return LanguageHelper.IsArabic ? $"القيمة لا يمكن أن تكون أكبر من {Max.Value}" : $"Value cannot be greater than {Max.Value}";
            }
            return string.Empty;
        }

        public string GetRangeValidationMessage()
        {
            if (Min.HasValue && Max.HasValue)
            {
                return LanguageHelper.IsArabic ? $"القيمة يجب أن تكون بين {Min.Value} و {Max.Value}" : $"Value must be between {Min.Value} and {Max.Value}";
            }
            if (Min.HasValue) return GetMinValidationMessage();
            if (Max.HasValue) return GetMaxValidationMessage();
            return string.Empty;
        }
    }

    // Central place to evolve password rules later
    public static class PasswordPolicy
    {
        // Server rule (edit here to make it more complex later)
        public static bool IsValid(string? password, int minLength)
        {
            if (string.IsNullOrEmpty(password)) return true; // not required; use [Required] if needed
            return password.Length >= minLength;
            // Example future rule:
            // return Regex.IsMatch(password, GetServerRegex(minLength));
        }

        // Client rule via built-in regex adapter (no custom JS needed)
        public static string GetClientRegex(int minLength)
        {
            // Simple: at least minLength characters
            return $"^.{{{minLength},}}$";

            // Future (example): at least one uppercase, one digit:
            // return $"^(?=.*[A-Z])(?=.*\\d).{{{minLength},}}$";
        }
    }

    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
    public sealed class ValidPasswordAttribute : ValidationAttribute, IClientModelValidator
    {
        /// <summary>
        /// Minimum length; default 6. You can override per property: [ValidPassword(MinLength = 8)]
        /// </summary>
        public int MinLength { get; set; } = 6;

        public ValidPasswordAttribute() { }

        public ValidPasswordAttribute(string errorMessage)
        {
            ErrorMessage = errorMessage;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var str = value as string;
            if (PasswordPolicy.IsValid(str, MinLength))
                return ValidationResult.Success;

            // Message in current language if none provided
            var message = string.IsNullOrWhiteSpace(ErrorMessage)
                ? (LanguageHelper.IsArabic ? $"كلمة المرور يجب أن تكون على الأقل {MinLength} أحرف." : $"Password must be at least {MinLength} characters.")
                : ErrorMessage!;

            return new ValidationResult(message);
        }

        // Emit built-in regex rule so jQuery Unobtrusive validates without custom JS
        public void AddValidation(ClientModelValidationContext context)
        {
            if (context == null) throw new ArgumentNullException(nameof(context));

            Merge(context.Attributes, "data-val", "true");

            var message = string.IsNullOrWhiteSpace(ErrorMessage)
                ? (LanguageHelper.IsArabic ? $"كلمة المرور يجب أن تكون على الأقل {MinLength} أحرف." : $"Password must be at least {MinLength} characters.")
                : ErrorMessage!;

            Merge(context.Attributes, "data-val-regex", message);
            Merge(context.Attributes, "data-val-regex-pattern", PasswordPolicy.GetClientRegex(MinLength));
        }

        private static void Merge(IDictionary<string, string> attrs, string key, string value)
        {
            if (!attrs.ContainsKey(key))
                attrs.Add(key, value);
        }
    }

    /// <summary>
    /// Validates latitude in the inclusive range [-90, 90].
    /// Accepts signed integers/decimals, Arabic/Indic digits, and Arabic decimal separator.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public sealed class LatAttribute : ValidationAttribute, IClientModelValidator
    {
        public bool IsRequired { get; }
        public double Min { get; } = -90d;
        public double Max { get; } = 90d;

        private string? _requiredMessage;
        private string? _formatMessage;
        private string? _rangeMessage;

        public string RequiredMessage
        {
            get => _requiredMessage ?? (LanguageHelper.IsArabic ? "يرجى إدخال خط العرض." : "Please enter the latitude.");
            set => _requiredMessage = value;
        }
        public string InvalidFormatMessage
        {
            get => _formatMessage ?? (LanguageHelper.IsArabic ? "تنسيق خط العرض غير صحيح." : "Invalid latitude format.");
            set => _formatMessage = value;
        }
        public string OutOfRangeMessage
        {
            get => _rangeMessage ?? (LanguageHelper.IsArabic ? "خط العرض يجب أن يكون بين -90 و 90." : "Latitude must be between -90 and 90.");
            set => _rangeMessage = value;
        }

        // Accept: signed integer/decimal (dot, Arabic decimal, or comma)
        private static readonly Regex SignedDecimal = new(@"^[\+\-]?\d+([\.٫,]\d+)?$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

        public LatAttribute() : this("yes") { }
        public LatAttribute(string required)
        {
            IsRequired = !string.Equals(required, "n", StringComparison.OrdinalIgnoreCase);
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext _)
        {
            if (value is null) return IsRequired ? new ValidationResult(RequiredMessage) : ValidationResult.Success;

            var s = Convert.ToString(value, CultureInfo.InvariantCulture)?.Trim();
            if (string.IsNullOrEmpty(s)) return IsRequired ? new ValidationResult(RequiredMessage) : ValidationResult.Success;

            if (!SignedDecimal.IsMatch(s)) return new ValidationResult(InvalidFormatMessage);

            s = GeoNormalize(s);
            if (!double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var num))
                return new ValidationResult(InvalidFormatMessage);

            if (num < Min || num > Max) return new ValidationResult(OutOfRangeMessage);

            return ValidationResult.Success;
        }

        public void AddValidation(ClientModelValidationContext context)
        {
            Merge(context.Attributes, "data-val", "true");

            // format (allow signed decimal)
            Merge(context.Attributes, "data-val-regex", InvalidFormatMessage);
            Merge(context.Attributes, "data-val-regex-pattern", @"^[\+\-]?\d+(\.\d+)?$");

            // range
            Merge(context.Attributes, "data-val-range", OutOfRangeMessage);
            Merge(context.Attributes, "data-val-range-min", Min.ToString(CultureInfo.InvariantCulture));
            Merge(context.Attributes, "data-val-range-max", Max.ToString(CultureInfo.InvariantCulture));
        }

        private static void Merge(IDictionary<string, string> attrs, string key, string value)
        {
            if (!attrs.ContainsKey(key)) attrs.Add(key, value);
        }

        /// <summary>
        /// Normalize Arabic/Indic digits and decimal separators to ASCII + dot.
        /// </summary>
        private static string GeoNormalize(string input)
        {
            var chars = input.ToCharArray();
            for (int i = 0; i < chars.Length; i++)
            {
                char c = chars[i];
                if (c >= '٠' && c <= '٩') chars[i] = (char)('0' + (c - '٠'));        // Arabic-Indic
                else if (c >= '۰' && c <= '۹') chars[i] = (char)('0' + (c - '۰'));     // Eastern Arabic-Indic
                else if (c == '٫' || c == ',') chars[i] = '.';                         // Arabic decimal or comma -> dot
            }
            return new string(chars);
        }
    }

    /// <summary>
    /// Validates longitude in the inclusive range [-180, 180].
    /// Accepts signed integers/decimals, Arabic/Indic digits, and Arabic decimal separator.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public sealed class LngAttribute : ValidationAttribute, IClientModelValidator
    {
        public bool IsRequired { get; }
        public double Min { get; } = -180d;
        public double Max { get; } = 180d;

        private string? _requiredMessage;
        private string? _formatMessage;
        private string? _rangeMessage;

        public string RequiredMessage
        {
            get => _requiredMessage ?? (LanguageHelper.IsArabic ? "يرجى إدخال خط الطول." : "Please enter the longitude.");
            set => _requiredMessage = value;
        }
        public string InvalidFormatMessage
        {
            get => _formatMessage ?? (LanguageHelper.IsArabic ? "تنسيق خط الطول غير صحيح." : "Invalid longitude format.");
            set => _formatMessage = value;
        }
        public string OutOfRangeMessage
        {
            get => _rangeMessage ?? (LanguageHelper.IsArabic ? "خط الطول يجب أن يكون بين -180 و 180." : "Longitude must be between -180 and 180.");
            set => _rangeMessage = value;
        }

        private static readonly Regex SignedDecimal = new(@"^[\+\-]?\d+([\.٫,]\d+)?$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

        public LngAttribute() : this("yes") { }
        public LngAttribute(string required)
        {
            IsRequired = !string.Equals(required, "n", StringComparison.OrdinalIgnoreCase);
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext _)
        {
            if (value is null) return IsRequired ? new ValidationResult(RequiredMessage) : ValidationResult.Success;

            var s = Convert.ToString(value, CultureInfo.InvariantCulture)?.Trim();
            if (string.IsNullOrEmpty(s)) return IsRequired ? new ValidationResult(RequiredMessage) : ValidationResult.Success;

            if (!SignedDecimal.IsMatch(s)) return new ValidationResult(InvalidFormatMessage);

            s = GeoNormalize(s);
            if (!double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var num))
                return new ValidationResult(InvalidFormatMessage);

            if (num < Min || num > Max) return new ValidationResult(OutOfRangeMessage);

            return ValidationResult.Success;
        }

        public void AddValidation(ClientModelValidationContext context)
        {
            Merge(context.Attributes, "data-val", "true");

            Merge(context.Attributes, "data-val-regex", InvalidFormatMessage);
            Merge(context.Attributes, "data-val-regex-pattern", @"^[\+\-]?\d+(\.\d+)?$");

            Merge(context.Attributes, "data-val-range", OutOfRangeMessage);
            Merge(context.Attributes, "data-val-range-min", Min.ToString(CultureInfo.InvariantCulture));
            Merge(context.Attributes, "data-val-range-max", Max.ToString(CultureInfo.InvariantCulture));
        }

        private static void Merge(IDictionary<string, string> attrs, string key, string value)
        {
            if (!attrs.ContainsKey(key)) attrs.Add(key, value);
        }

        private static string GeoNormalize(string input)
        {
            var chars = input.ToCharArray();
            for (int i = 0; i < chars.Length; i++)
            {
                char c = chars[i];
                if (c >= '٠' && c <= '٩') chars[i] = (char)('0' + (c - '٠'));
                else if (c >= '۰' && c <= '۹') chars[i] = (char)('0' + (c - '۰'));
                else if (c == '٫' || c == ',') chars[i] = '.';
            }
            return new string(chars);
        }
    }

    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public sealed class TodayAttribute : ValidationAttribute, IClientModelValidator
    {
        public bool IsRequired { get; }

        private string? _requiredMessage;
        private string? _pastMessage;
        private string? _invalidMessage;

        public string RequiredMessage
        {
            get => _requiredMessage ?? (LanguageHelper.IsArabic ? "يرجى إدخال التاريخ." : "Please enter the date.");
            set => _requiredMessage = value;
        }

        public string PastDateMessage
        {
            get => _pastMessage ?? (LanguageHelper.IsArabic ? "لا يمكن أن يكون التاريخ قبل اليوم." : "The date cannot be before today.");
            set => _pastMessage = value;
        }

        public string InvalidDateMessage
        {
            get => _invalidMessage ?? (LanguageHelper.IsArabic ? "تاريخ غير صالح." : "Invalid date.");
            set => _invalidMessage = value;
        }

        public TodayAttribute() : this("yes") { }
        public TodayAttribute(string required)
        {
            IsRequired = !IsFalseToken(required);
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext _)
        {
            // Required handling
            if (value is null) return IsRequired ? new ValidationResult(RequiredMessage) : ValidationResult.Success;

            // Normalize to a DateTime (date-only comparison)
            if (!TryGetDateOnly(value, out var dateOnly, out var invalid))
                return new ValidationResult(InvalidDateMessage);

            // Compare to "today" (server local calendar date)
            var today = DateTime.Today;
            if (dateOnly.Date < today)
                return new ValidationResult(PastDateMessage);

            return ValidationResult.Success;
        }

        public void AddValidation(ClientModelValidationContext context)
        {
            Merge(context.Attributes, "data-val", "true");

            if (IsRequired)
                Merge(context.Attributes, "data-val-required", RequiredMessage);

            // Custom rule: datenotpast
            var todayIso = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            Merge(context.Attributes, "data-val-datenotpast", PastDateMessage);
            Merge(context.Attributes, "data-val-datenotpast-today", todayIso);

            // Hint browsers (type="date") to block earlier dates
            Merge(context.Attributes, "min", todayIso);
        }

        private static void Merge(IDictionary<string, string> attrs, string key, string value)
        {
            if (!attrs.ContainsKey(key))
                attrs.Add(key, value);
        }

        private static bool IsFalseToken(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) return false;
            var t = s.Trim();
            return t.Equals("n", StringComparison.OrdinalIgnoreCase);
        }

        private static bool TryGetDateOnly(object value, out DateTime date, out bool invalid)
        {
            invalid = false;
            date = default;

            switch (value)
            {
                case DateTime dt:
                    date = dt.Date;
                    return true;

                case DateOnly donly:
                    date = new DateTime(donly.Year, donly.Month, donly.Day);
                    return true;

                case string s:
                    // Try ISO first (yyyy-MM-dd), then current culture, then invariant
                    if (DateTime.TryParseExact(s.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var iso))
                    { date = iso.Date; return true; }
                    if (DateTime.TryParse(s, CultureInfo.CurrentCulture, DateTimeStyles.None, out var cur))
                    { date = cur.Date; return true; }
                    if (DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out var inv))
                    { date = inv.Date; return true; }
                    invalid = true; return false;

                default:
                    invalid = true; return false;
            }
        }
    }

    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public sealed class CompareDateAttribute : ValidationAttribute, IClientModelValidator
    {
        public string OtherProperty { get; }
        public bool AllowEqual { get; set; } = true;

        private string? _message;

        public string ErrorMessageText
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(_message)) return _message!;
                return LanguageHelper.IsArabic
                    ? "يجب أن يكون التاريخ مساويًا أو أكبر من تاريخ البداية."
                    : "The date must be on or after the start date.";
            }
            set => _message = value;
        }

        public CompareDateAttribute(string otherProperty)
        {
            if (string.IsNullOrWhiteSpace(otherProperty))
                throw new ArgumentNullException(nameof(otherProperty));
            OtherProperty = otherProperty;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            // Get other value via reflection (case-insensitive)
            var instance = validationContext.ObjectInstance;
            var otherProp = instance.GetType().GetProperty(
                OtherProperty,
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

            if (otherProp == null)
            {
                // Misconfiguration: fail loudly for developers (or return Success to be lenient)
                return new ValidationResult($"CompareDate: property '{OtherProperty}' not found.");
            }

            var otherVal = otherProp.GetValue(instance);

            // If either side is null/empty → let other validators (e.g., [Required]) handle it
            if (!TryGetDateOnly(value, out var right) || !TryGetDateOnly(otherVal, out var left))
                return ValidationResult.Success;

            // Compare date-only
            var cmp = DateTime.Compare(right.Date, left.Date);
            var ok = AllowEqual ? cmp >= 0 : cmp > 0;

            if (ok) return ValidationResult.Success;

            // Try to use display names in message
            var thisDisplay = GetDisplayName(validationContext.MemberName, validationContext.ObjectType) ?? validationContext.MemberName ?? "This date";
            var otherDisplay = GetDisplayName(otherProp.Name, validationContext.ObjectType) ?? otherProp.Name;

            var msg = string.IsNullOrWhiteSpace(_message)
                ? (LanguageHelper.IsArabic
                    ? (AllowEqual
                        ? $"{thisDisplay} يجب أن يكون في {otherDisplay} أو بعده."
                        : $"{thisDisplay} يجب أن يكون بعد {otherDisplay}.")
                    : (AllowEqual
                        ? $"{thisDisplay} must be on or after {otherDisplay}."
                        : $"{thisDisplay} must be after {otherDisplay}."))
                : _message!;

            return new ValidationResult(msg);
        }

        public void AddValidation(ClientModelValidationContext context)
        {
            Merge(context.Attributes, "data-val", "true");

            // Message (use final resolved server message)
            Merge(context.Attributes, "data-val-comparedate", ErrorMessageText);

            // Other property name (unqualified; adapter will resolve the full name)
            Merge(context.Attributes, "data-val-comparedate-other", OtherProperty);

            // AllowEqual flag
            Merge(context.Attributes, "data-val-comparedate-allowequal", AllowEqual ? "true" : "false");
        }

        private static void Merge(IDictionary<string, string> attrs, string key, string value)
        {
            if (!attrs.ContainsKey(key)) attrs.Add(key, value);
        }

        private static bool TryGetDateOnly(object? value, out DateTime date)
        {
            date = default;

            if (value is null) return false;

            switch (value)
            {
                case DateTime dt:
                    date = dt.Date; return true;

                case DateOnly dOnly:
                    date = new DateTime(dOnly.Year, dOnly.Month, dOnly.Day); return true;

                case string s when !string.IsNullOrWhiteSpace(s):
                    var str = s.Trim();

                    // Prefer ISO yyyy-MM-dd (browser date input), then current culture, then invariant
                    if (DateTime.TryParseExact(str, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var iso))
                    { date = iso.Date; return true; }
                    if (DateTime.TryParse(str, CultureInfo.CurrentCulture, DateTimeStyles.None, out var cur))
                    { date = cur.Date; return true; }
                    if (DateTime.TryParse(str, CultureInfo.InvariantCulture, DateTimeStyles.None, out var inv))
                    { date = inv.Date; return true; }

                    return false;

                default:
                    return false;
            }
        }

        private static string? GetDisplayName(string? propName, Type containerType)
        {
            if (string.IsNullOrWhiteSpace(propName)) return null;
            var pi = containerType.GetProperty(propName,
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            if (pi == null) return propName;

            var display = pi.GetCustomAttribute<System.ComponentModel.DisplayNameAttribute>();
            if (display != null && !string.IsNullOrWhiteSpace(display.DisplayName))
                return display.DisplayName;

            var displayAttr = pi.GetCustomAttribute<DisplayAttribute>();
            if (displayAttr != null && !string.IsNullOrWhiteSpace(displayAttr.GetName()))
                return displayAttr.GetName();

            return pi.Name;
        }
    }

    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public sealed class ConfirmPasswordAttribute : ValidationAttribute, IClientModelValidator
    {
        public string OtherProperty { get; }
        public bool IsRequired { get; }
        public bool Trim { get; set; } = true;
        public bool CaseSensitive { get; set; } = true;

        private string? _requiredMessage;
        private string? _mismatchMessage;

        public string RequiredMessage
        {
            get => _requiredMessage ?? (LanguageHelper.IsArabic ? "يرجى تأكيد كلمة المرور." : "Please confirm the password.");
            set => _requiredMessage = value;
        }

        public string MismatchMessage
        {
            get => _mismatchMessage ?? (LanguageHelper.IsArabic ? "كلمتا المرور غير متطابقتين." : "Passwords do not match.");
            set => _mismatchMessage = value;
        }

        public ConfirmPasswordAttribute(string otherProperty) : this(otherProperty, "yes") { }
        public ConfirmPasswordAttribute(string otherProperty, string required)
        {
            if (string.IsNullOrWhiteSpace(otherProperty))
                throw new ArgumentNullException(nameof(otherProperty));

            OtherProperty = otherProperty;
            IsRequired = !IsFalseToken(required);
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext context)
        {
            var instance = context.ObjectInstance;
            var otherProp = instance.GetType().GetProperty(
                OtherProperty,
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

            if (otherProp == null)
                return new ValidationResult($"ConfirmPassword: property '{OtherProperty}' not found.");

            var orig = otherProp.GetValue(instance) as string;
            var confirm = value as string;

            if (Trim)
            {
                orig = orig?.Trim();
                confirm = confirm?.Trim();
            }

            // Required: if confirm is empty => error (always when IsRequired=true,
            // or when password has value even if IsRequired=false)
            if (string.IsNullOrEmpty(confirm))
            {
                if (IsRequired || !string.IsNullOrEmpty(orig))
                    return new ValidationResult(RequiredMessage);
                return ValidationResult.Success;
            }

            // If original is empty and confirm has value, treat as mismatch
            if (string.IsNullOrEmpty(orig))
                return new ValidationResult(MismatchMessage);

            var comparison = CaseSensitive ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
            return string.Equals(orig, confirm, comparison)
                ? ValidationResult.Success
                : new ValidationResult(MismatchMessage);
        }

        public void AddValidation(ClientModelValidationContext context)
        {
            Merge(context.Attributes, "data-val", "true");

            if (IsRequired)
                Merge(context.Attributes, "data-val-required", RequiredMessage);

            // custom client rule
            Merge(context.Attributes, "data-val-confirmpassword", MismatchMessage);
            Merge(context.Attributes, "data-val-confirmpassword-other", OtherProperty);
            Merge(context.Attributes, "data-val-confirmpassword-trim", Trim ? "true" : "false");
            Merge(context.Attributes, "data-val-confirmpassword-casesensitive", CaseSensitive ? "true" : "false");
        }

        private static void Merge(IDictionary<string, string> attrs, string key, string value)
        {
            if (!attrs.ContainsKey(key)) attrs.Add(key, value);
        }

        private static bool IsFalseToken(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) return false;
            var t = s.Trim();
            return t.Equals("no", StringComparison.OrdinalIgnoreCase)
                || t.Equals("n", StringComparison.OrdinalIgnoreCase)
                || t.Equals("false", StringComparison.OrdinalIgnoreCase)
                || t.Equals("0", StringComparison.OrdinalIgnoreCase);
        }
    }
}
