using Microsoft.AspNetCore.Http;

namespace VuexyBase.Domain.Validations
{
	public static class LanguageHelper
	{
		private static IHttpContextAccessor? _httpContextAccessor;

		public static void Configure(IHttpContextAccessor httpContextAccessor)
		{
			_httpContextAccessor = httpContextAccessor;
		}

		public static string GetCurrentLanguage()
		{
			try
			{
				var context = _httpContextAccessor?.HttpContext;
				if (context == null) return "ar";

				var headers = context.Request.Headers;
				var path = context.Request.Path.Value?.ToLowerInvariant() ?? "";
				var referer = headers["Referer"].ToString().ToLowerInvariant();

				// Dashboard is always Arabic
				if (path.Contains("/dashboard") || path.Contains("/admin") || 
				    referer.Contains("/dashboard") || referer.Contains("/admin") ||
				    (!path.Contains("/api") && !referer.Contains("/api") && !referer.Contains("swagger")))
				{
					return "ar";
				}

				// For API requests, check language headers
				string? lang = headers["lang"].ToString();
				if (string.IsNullOrWhiteSpace(lang)) lang = headers["language"].ToString();
				if (string.IsNullOrWhiteSpace(lang)) lang = headers["Accept-Language"].ToString();

				// Default Arabic when nothing is provided
				if (string.IsNullOrWhiteSpace(lang)) return "ar";
				
				lang = lang.Trim().ToLowerInvariant();
				// Values can be like: en-US,en;q=0.9 (we only care about primary tag)
				if (lang.Contains(',')) lang = lang.Split(',')[0];
				if (lang.Contains(';')) lang = lang.Split(';')[0];
				
				return lang == "en" || lang.StartsWith("en") ? "en" : "ar";
			}
			catch
			{
				return "ar";
			}
		}

		public static bool IsArabic => GetCurrentLanguage() == "ar";
	}
}
