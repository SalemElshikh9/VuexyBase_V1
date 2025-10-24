using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Options;
using System.Globalization;
using VuexyBase.Application.Application.Middleware.Serilog;
using VuexyBase.Application.Persistence;
using VuexyBase.Dashboard.Middlewares;
using VuexyBase.Domain.Entities.Identities;
using VuexyBase.Infrastructure.Configurations;

namespace VuexyBase.Dashboard
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ^^API^^
            builder.AddAutofac();

            builder.Services.AddAPIConfiguration(builder.Configuration);

            // ^^MVC^^
            builder.Services.AddMVCConfiguration();

            #region Identity & Encryption

            builder.Services.AddDbContextServices(builder.Configuration);
            builder.Services.AddSecretKeys(builder.Configuration);
            // Configure Identity
           
            builder.Services.AddDefaultIdentityServices();

            builder.Services .AddApplicationCookieOptions();
            #endregion

            #region Services
            builder.Services.AddSingletonServices();
            builder.Services.AddScopedServices();
            builder.Services.AddTransientServices();
            builder.Services.AddServicesScanner();
            #endregion

            builder.Services.AddHttpContextAccessor();

            builder.Services.AddLocalizationServices();

            builder.Services.AddSeedingData();

            builder.Services.AddFluentValidation();

            builder.Services.AddRateLimiting();

            builder.Services.AddSignalR();

            // Add Serilog logging services

         //   builder.AddLoggingServices();

            Serilog.Debugging.SelfLog.Enable(msg =>
            {
                File.AppendAllText("serilog-errors.txt", msg + Environment.NewLine);
            });


            var app = builder.Build();

            // ^^MVC^^
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage(); // تفاصيل كاملة في التطوير
            }
            else
            {
                app.UseExceptionHandler("/Home/Error"); // صفحة خطأ عامة
                app.UseHsts();
            }

           
           


            app.UseHttpsRedirection();

            app.UseStaticFiles();


            var supportedCultures = new[] { "en", "ar" };
            var localizationOptions = new RequestLocalizationOptions
            {
                DefaultRequestCulture = new RequestCulture("en"),
                SupportedCultures = supportedCultures.Select(c => new CultureInfo(c)).ToList(),
                SupportedUICultures = supportedCultures.Select(c => new CultureInfo(c)).ToList()
            };

            app.UseRequestLocalization(localizationOptions);


            app.UseRouting();

            var locOptions = app.Services.GetRequiredService<IOptions<RequestLocalizationOptions>>();

           // app.UseRequestLocalization(app.Services.GetRequiredService<IOptions<RequestLocalizationOptions>>().Value);

            app.UseAuthentication();

            app.UseAuthorization();


            //Custom Middleware
            app.UseMiddleware<TransactionMiddleware>();

            app.UseMiddleware<GlobalErrorHandlerMiddleware>();
            //    app.UseMiddleware<RequestResponseLoggingMiddleware>();
            app.UseUserContext();
          

            app.UseRateLimiter();
          

            // ^^API^^
            app.UseSwagger();
            app.UseSwaggerUI();
          


            app.MapControllers();

            // ^^MVC^^
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
