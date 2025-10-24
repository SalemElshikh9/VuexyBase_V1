using Microsoft.Extensions.Localization;
using System;

namespace VuexyBase.Application.Services.Localization
{
    public class JsonStringLocalizerFactory : IStringLocalizerFactory
    {
        private readonly IStringLocalizer _singletonLocalizer;

        // حقن النسخة الوحيدة (Singleton) من IStringLocalizer
        public JsonStringLocalizerFactory(IStringLocalizer singletonLocalizer)
        {
            _singletonLocalizer = singletonLocalizer;
        }

        // إرجاع النسخة العاملة من LocalizationService
        public IStringLocalizer Create(Type resourceSource)
        {
            return _singletonLocalizer;
        }

        // إرجاع النسخة العاملة من LocalizationService
        public IStringLocalizer Create(string baseName, string location)
        {
            return _singletonLocalizer;
        }
    }
}
