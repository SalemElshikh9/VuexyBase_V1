using Autofac;
using Autofac.Core;
using Autofac.Extensions.DependencyInjection;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using Serilog.Events;
using Serilog.Sinks.MSSqlServer;
using Swashbuckle.AspNetCore.SwaggerGen;
using Swashbuckle.AspNetCore.SwaggerUI;
using System.Reflection;
using System.Text;
using System.Threading.RateLimiting;
using VuexyBase.Application.Application.Contracts.Application.Countries;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.Auth;
using VuexyBase.Infrastructure.Infrastructure.Validations;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.Category;
using VuexyBase.Application.Application.Contracts.Infrastructure.Email;
using VuexyBase.Application.Application.Contracts.Infrastructure.IO;
using VuexyBase.Application.Application.Contracts.Infrastructure.Notifications.Firebase;
using VuexyBase.Application.Application.Contracts.Infrastructure.SMS.FourJawaly;
using VuexyBase.Application.Application.DependencyInjection;
using VuexyBase.Application.Application.Services.Countries;
using VuexyBase.Application.Application.Services.Dashboard.Auth;
using VuexyBase.Application.Application.Services.Dashboard.Category;
using VuexyBase.Application.Application.Services.Shared.Email;
using VuexyBase.Application.Common.Extensions;
using VuexyBase.Application.Common.Helpers;
using VuexyBase.Application.Persistence;
using VuexyBase.Application.Services.Localization;
using VuexyBase.Domain.Entities.Identities;
using VuexyBase.Domain.Entities.Logs;
using VuexyBase.Infrastructure.Infrastructure.Configurations;
using VuexyBase.Infrastructure.Infrastructure.Configurations.Serilog;
using VuexyBase.Infrastructure.Infrastructure.DependencyInjection;
using VuexyBase.Infrastructure.Infrastructure.Services.IO;
using VuexyBase.Infrastructure.Infrastructure.Services.SMS.FourJawaly;
using VuexyBase.Infrastructure.Services.Notifications.Firebase;
using VuexyBase.Application.Application.Services.Dashboard.UserShortcut;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.UserShortcut;
using VuexyBase.Application.Application.Services.Dashboard.MenuConfiguration;
using VuexyBase.Application.Application.Services.Dashboard.SidebarMenu;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.SidebarMenu;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.MenuConfiguration;

namespace VuexyBase.Infrastructure.Configurations
{
    public static class GeneralConfiguration
    {
        #region Identity & Encryption
        public static void AddDbContextServices(this IServiceCollection services, IConfiguration Configuration)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection"));
                options.UseLazyLoadingProxies();
            });
        }

        public static void AddDefaultIdentityServices(this IServiceCollection services)
        {
            services.AddDefaultIdentity<ApplicationDbUser>(options =>
            {
                options.User.RequireUniqueEmail = false;
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                options.Password.RequiredLength = 6;
                options.Password.RequiredUniqueChars = 0;
            }).AddRoles<IdentityRole>()/*.AddDefaultUI()*/.AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders(); 
        }

        public static void AddJWTServices(this IServiceCollection services, IConfiguration Configuration)
        {
            services.AddAuthentication(options => { }).AddJwtBearer(options =>
            {
                options.SaveToken = true;
                options.RequireHttpsMetadata = true;
                options.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidAudience = Configuration["JWT:Site"],
                    ValidIssuer = Configuration["JWT:Site"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Configuration["JWT:SigningKey"]!))
                };
            });
        }

        public static void AddSecretKeys(this IServiceCollection services, IConfiguration Configuration)
        {
            CryptographyExtension.Key = Configuration["Encryption:Key"]!;

            #region FourJawaly
            FourJawalyService.SenderName = Configuration["FourJawaly:sender_name"]!;
            FourJawalyService.AppKey = Configuration["FourJawaly:app_key"]!;
            FourJawalyService.AppSecret = Configuration["FourJawaly:app_secret"]!;
            FourJawalyService.Url = Configuration["FourJawaly:url"]!;
            #endregion
        }
        #endregion

        #region Services

        public static void AddScopedServices(this IServiceCollection services)
        {
            //services.AddScoped<ITestService, TestService>();

        }


        public static void AddTransientServices(this IServiceCollection services)
        {
            #region SMS
            services.AddTransient<IFourJawalyService, FourJawalyService>();
            #endregion

            #region Notifications
            services.AddTransient<IFirebaseService, FirebaseService>();
            #endregion

            #region IO
            services.AddTransient<IFileService, FileService>();
            #endregion

            #region Identities
            services.AddTransient<IAuthService, AuthService>();
            #endregion

            #region
            services.AddTransient<ICountriesService, CountriesService>();
            #endregion

            #region Email
            services.AddTransient<IEmailService, EmailService>();
            #endregion

            services.AddTransient<ICategoryService, CategoryService>();

            #region User Shortcuts
            services.AddTransient<IUserShortcutService, UserShortcutService>();
            #endregion

            #region Menu Configuration
            services.AddTransient<IMenuConfigurationService, MenuConfigurationService>();
            services.AddTransient<ISidebarMenuService, SidebarMenuService>();
            #endregion

            #region Mapping Service
            services.AddTransient<VuexyBase.Application.Application.Services.IMappingService, VuexyBase.Application.Application.Services.MappingService>();
            #endregion

            #region Error Service
            services.AddTransient<VuexyBase.Application.Application.Services.IErrorService, VuexyBase.Application.Application.Services.ErrorService>();
            #endregion

        }

        public static void AddSingletonServices(this IServiceCollection services)
        {
            //services.AddSingleton<ITestService, TestService>();
        }

        #region Scanner
        public static void AddServicesScanner(this IServiceCollection services)
        {
            services.Scan(scan => scan
                .FromAssemblyOf<AssemblyHelper>()
                .AddClasses(classes => classes.Where(type =>
                    (type.IsInterface || type.IsClass) &&
                    (type.Name.EndsWith("Service") || type.Name.EndsWith("Services"))
                ))
                .AsImplementedInterfaces()
                .WithTransientLifetime()
            );
        }
        #endregion

        #endregion

        #region Localization
        public static void AddLocalizationServices(this IServiceCollection services)
        {
            //options => options.ResourcesPath = "Resources"
            services.AddLocalization();
            services.AddScoped<IStringLocalizer, LocalizationService>();
            services.AddSingleton<IStringLocalizerFactory, JsonStringLocalizerFactory>();
        }

        #endregion

        #region Firebase
        public static void AddFireBase(this IServiceCollection services, IConfiguration configuration)
        {
            var firebaseConfig = configuration.GetSection("Firebase").Get<Dictionary<string, string>>();

            if (firebaseConfig == null)
                throw new InvalidOperationException("Firebase configuration is missing from appsettings.json");

            var credentialJson = System.Text.Json.JsonSerializer.Serialize(firebaseConfig);

            //^^Uncomment to use firebase if you put your credentials in appsettings.json^^
            //FirebaseApp.Create(new AppOptions()
            //{
            //    Credential = GoogleCredential.FromJson(credentialJson)
            //});
        }
        #endregion

        #region Fluent Validation
        public static void AddFluentValidation(this IServiceCollection services)
        {
            services.AddValidatorsFromAssembly(typeof(AssemblyHelper).Assembly);

            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

            services.AddFluentValidationAutoValidation();

            services.AddFluentValidationClientsideAdapters();
        }
        #endregion
        #region Autofac Setup


        public static void AddAutofac(this WebApplicationBuilder builder)
        {
            builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());

            builder.Host.ConfigureContainer<ContainerBuilder>((context, containerBuilder) =>
            {
                containerBuilder.RegisterModule(new ApplicationModule());
                containerBuilder.RegisterModule(new InfrastructureModule());
            });
        }


        #endregion


        #region API Configuration
        public static void AddAPIConfiguration(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddControllers()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
                });

            services.AddEndpointsApiExplorer();

            services.AddSwaggerGen();

            services.AddTransient<IConfigureOptions<SwaggerGenOptions>, SwaggerConfiguration>();

            services.AddTransient<IConfigureOptions<SwaggerUIOptions>, SwaggerUIConfiguration>();

            services.AddJWTServices(configuration);

            services.AddFireBase(configuration);
        }
        #endregion

        #region MVC Configuration
        public static void AddMVCConfiguration(this IServiceCollection services)
        {
            services.AddControllersWithViews(options =>
            {
                // تعطيل ASP.NET default required attribute للحقول non-nullable
                options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
            })
                .AddDataAnnotationsLocalization(options => {
                    options.DataAnnotationLocalizerProvider = (type, factory) => factory.Create(typeof(LocalizationService));
                });

            services.AddRazorPages();

            // Register custom validation adapters
            services.AddSingleton<IValidationAttributeAdapterProvider, VuexyBase.Infrastructure.Infrastructure.Validations.ValidationAttributeAdapterProvider>();
        }
        #endregion

        #region Rate Limiting
        public static void AddRateLimiting(this IServiceCollection services)
        {
            services.AddRateLimiter(options =>
             {
                 static FixedWindowRateLimiterOptions CreateLimiter(int permitLimit, int windowSeconds, int queueLimit) =>
                     new()
                     {
                         PermitLimit = permitLimit,
                         Window = TimeSpan.FromSeconds(windowSeconds),
                         QueueLimit = queueLimit
                     };

                 // Define policies
                 options.AddPolicy("Restrict", httpContext =>
                     RateLimitPartition.GetFixedWindowLimiter(
                         httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                         _ => CreateLimiter(permitLimit: 1, windowSeconds: 5, queueLimit: 1)));

                 options.AddPolicy("Normal", httpContext =>
                     RateLimitPartition.GetFixedWindowLimiter(
                         httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                         _ => CreateLimiter(permitLimit: 1, windowSeconds: 1, queueLimit: 1)));

                 options.AddPolicy("Open", httpContext =>
                     RateLimitPartition.GetFixedWindowLimiter(
                         httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                         _ => CreateLimiter(permitLimit: 5, windowSeconds: 1, queueLimit: 5)));


                 options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
             });
        }
        #endregion

        #region Seeding
        public static void AddSeedingData(this IServiceCollection services)
        {
            services.AddHostedService<SeedingConfiguration>();
        }
        #endregion


        #region Serilog

        public static void AddLoggingServices(this WebApplicationBuilder builder)
        {
            builder.Services.AddSerilog();
            builder.Host.UseSerilog();
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
            Serilog.Log.Logger = new LoggerConfiguration()
                .Filter.ByIncludingOnly(e => e.Level is LogEventLevel.Error or LogEventLevel.Information)
                .Filter.ByIncludingOnly("FilterType = 'dummy_filter'")
                .Enrich.FromLogContext()
                .WriteTo.Console()
                .WriteTo.MSSqlServer(
                    connectionString: connectionString,
                    sinkOptions: new MSSqlServerSinkOptions
                    {
                        TableName = "Logs",
                        //TableName = "Emirate_DBUser.HttpRequestLogs"
                        //TableName = "HttpRequestLogs",   // اسم الجدول فقط
                        AutoCreateSqlTable = true,
                    },
                    columnOptions: SqlColumns.ColumnOptions()
                )
                .CreateLogger();

        }


        #endregion
        //No configurations below!
        #region Mappers

        #endregion

        #region CORS

        #endregion

        #region Session - Cookies
        public static IServiceCollection AddApplicationCookieOptions(this IServiceCollection services)
        {
            services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/DashboardAuth/Login";  // مسار تسجيل الدخول
                options.AccessDeniedPath = "/Home/AccessDenied"; // مسار رفض الوصول

                options.Cookie.HttpOnly = true;   // منع جافاسكريبت من قراءة الكوكي
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // ضمان إرسالها فقط مع HTTPS
                options.Cookie.SameSite = SameSiteMode.Strict; // منع إرسالها إلى مواقع أخرى (حماية ضد CSRF)

                options.ExpireTimeSpan = TimeSpan.FromDays(60);  // انتهاء الجلسة بعد 60 يوم
                options.SlidingExpiration = true; // تجديد الجلسة تلقائيًا لو المستخدم شغال
            });

            return services;
        }
        #endregion
    }
}
