using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Localization;
using Newtonsoft.Json;
using VuexyBase.Application.Common.Helpers;

namespace VuexyBase.Application.Services.Localization
{
    public class LocalizationService : IStringLocalizer
    {
        private readonly Lazy<List<JsonLocalization>> _localizations;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public LocalizationService(IHttpContextAccessor httpContextAccessor, IHostEnvironment hostEnvironment)
        {
            _httpContextAccessor = httpContextAccessor;

            _localizations = new Lazy<List<JsonLocalization>>(() =>
            {
                var localizations = new List<JsonLocalization>();
                
                // المسار المركزي الجديد (مرن ويعمل في كل المشاريع)
                var folderPath = Path.Combine(hostEnvironment.ContentRootPath, "Resources", "Localization");

                if (!Directory.Exists(folderPath))
                {
                    Console.WriteLine($"Warning: Localization folder not found at: {folderPath}");
                    return localizations;
                }

                // قراءة جميع ملفات .json في مجلد الترجمة
                foreach (var file in Directory.GetFiles(folderPath, "*.json"))
                {
                    try
                    {
                        var content = File.ReadAllText(file);
                        var list = JsonConvert.DeserializeObject<List<JsonLocalization>>(content) ?? new List<JsonLocalization>();
                        localizations.AddRange(list);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error reading localization file {file}: {ex.Message}");
                    }
                }
                
                return localizations;
            });
        }

        public LocalizedString this[string name]
        {
            get
            {
                var value = GetString(name);
                return new LocalizedString(name, value ?? name, resourceNotFound: value == null);
            }
        }

        public LocalizedString this[string name, params object[] arguments]
        {
            get
            {
                var format = GetString(name);
                var value = string.Format(format ?? name, arguments);
                return new LocalizedString(name, value, resourceNotFound: format == null);
            }
        }

        public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures)
        {
            var culture = GetCurrentCulture();
            return _localizations.Value
                .Where(l => l.LocalizedValue.ContainsKey(culture))
                .Select(l => new LocalizedString(l.Key, l.LocalizedValue[culture], resourceNotFound: false));
        }

        private string GetString(string name)
        {
            var culture = GetCurrentCulture();
            var localizedItem = _localizations.Value.FirstOrDefault(l => l.Key == name && l.LocalizedValue.ContainsKey(culture));
            return localizedItem?.LocalizedValue[culture] ?? name;
        }

        private string GetCurrentCulture()
        {
            var culture = _httpContextAccessor?.HttpContext?
                .Features.Get<IRequestCultureFeature>()?
                .RequestCulture.UICulture.TwoLetterISOLanguageName;

            return string.IsNullOrEmpty(culture) ? "ar" : culture;
        }
    }

    public class JsonLocalization
    {
        public string Key { get; set; }
        public Dictionary<string, string> LocalizedValue { get; set; } = new Dictionary<string, string>();
    }
}
