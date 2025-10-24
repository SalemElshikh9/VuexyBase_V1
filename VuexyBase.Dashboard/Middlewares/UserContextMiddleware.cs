using Microsoft.AspNetCore.Localization;

using System.Globalization;
using System.Security.Claims;
using VuexyBase.Application.Common.Extensions;
using VuexyBase.Application.Common.Helpers;

namespace VuexyBase.Dashboard.Middlewares
{
    public class UserContextMiddleware
    {
        private readonly RequestDelegate _next;
        private static readonly HashSet<string> Supported = new(StringComparer.OrdinalIgnoreCase) { "ar", "en" };

        public UserContextMiddleware(RequestDelegate next) => _next = next;

        public async Task Invoke(HttpContext ctx)
        {
            // IDs
            var userId = ctx.User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
            BaseHelper.ApiUserId = userId;
            BaseHelper.WebUserId = userId;

            // Resolve lang: Cookie("Culture") -> RequestLocalization -> Accept-Language -> "ar"
            var cookieLang = Normalize(ctx.Request.Cookies.TryGetValue("Culture", out var c) ? c : null);
            var featureLang = Normalize(ctx.Features.Get<IRequestCultureFeature>()?.RequestCulture.UICulture?.Name);
            var headerLang = Normalize(ctx.Request.Headers.AcceptLanguage.FirstOrDefault());

            var lang = cookieLang ?? featureLang ?? headerLang ?? "ar";

            // Ensure cookie exists & valid
            if (cookieLang is null)
            {
                ctx.Response.Cookies.Append("Culture", lang, new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddYears(1),
                    IsEssential = true,
                    HttpOnly = false,
                    Secure = ctx.Request.IsHttps,
                    SameSite = SameSiteMode.Lax
                });
            }

            BaseHelper.ApiLang = lang;
            BaseHelper.WebLang = lang;

            // اضبط CultureInfo فقط لو مش مفعّل UseRequestLocalization
            // (لو مفعل، سيب إدارة الثقافة للـ middleware الرسمي)
            // var ci = new CultureInfo(lang);
            // CultureInfo.CurrentCulture = ci;
            // CultureInfo.CurrentUICulture = ci;

            await _next(ctx);
        }

        private static string? Normalize(string? lang)
        {
            if (string.IsNullOrWhiteSpace(lang)) return null;
            var token = lang.Split(',', ';').FirstOrDefault()?.Trim();
            if (string.IsNullOrWhiteSpace(token)) return null;
            if (token.Length > 2) token = token[..2];
            token = token.ToLowerInvariant();
            return Supported.Contains(token) ? token : null;
        }
    }
        public static class UserContextMiddlewareExtension
    {
        public static IApplicationBuilder UseUserContext(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<UserContextMiddleware>();
        }
    }
}
