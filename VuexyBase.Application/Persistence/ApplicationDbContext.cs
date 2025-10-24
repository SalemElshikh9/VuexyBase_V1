using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VuexyBase.Domain.Entities;
using VuexyBase.Domain.Entities.Authorization;
using VuexyBase.Domain.Entities.Chats;
using VuexyBase.Domain.Entities.Cities;
using VuexyBase.Domain.Entities.Districtes;
using VuexyBase.Domain.Entities.Countries;
using VuexyBase.Domain.Entities.Favorites;
using VuexyBase.Domain.Entities.Finanical;
using VuexyBase.Domain.Entities.General;
using VuexyBase.Domain.Entities.Identities;
using VuexyBase.Domain.Entities.Logs;
using VuexyBase.Domain.Entities.More;
using VuexyBase.Domain.Entities.Notifications;
using VuexyBase.Domain.Entities.Orders;
using VuexyBase.Domain.Entities.Payments;
using VuexyBase.Domain.Entities.Rates;
using VuexyBase.Domain.Enums.Authorization;
using VuexyBase.Domain.Enums.Orders;
using VuexyBase.Application.Persistence.Configurations;
using VuexyBase.Application.Application.ViewModels.SubCategory;

namespace VuexyBase.Application.Persistence
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationDbUser>
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        // Chats
        public DbSet<ConnectedUser> ConnectedUsers { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Room> Rooms { get; set; }

        // Favorites
        public DbSet<UserFavorite> UserFavorites { get; set; }

        // General
        public DbSet<DeviceToken> DeviceTokens { get; set; }
        public DbSet<AppInfo> AppInfos { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<SubCategory> SubCategories { get; set; }
        public DbSet<LogException> LogExceptions { get; set; }
        public DbSet<Setting> Settings { get; set; }

        // More
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<FAQ> FAQs { get; set; }
        public DbSet<Slider> Sliders { get; set; }
        public DbSet<Social> Socials { get; set; }
        //countries 
        public DbSet<Country> Countries { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<District> Districts { get; set; }

        // Orders
        public DbSet<CancellationReason> CancellationReasons { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<ReturnImage> ReturnImages { get; set; }


        // Notifications
        public DbSet<DashboardNotification> DashboardNotifications { get; set; }
        public DbSet<UserNotification> UserNotifications { get; set; }
        public DbSet<AdminNotification> AdminNotifications { get; set; }

        // Payments
        public DbSet<PaymentTransaction> PaymentTransactions { get; set; }

        // Rates
        public DbSet<UserRate> UserRates { get; set; }

        // IntroScreens
        public DbSet<IntroScreen> IntroScreens { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }

        public DbSet<Log> Logs { get; set; }

        // Financial
        public DbSet<TransferRequest> TransferRequests { get; set; }

        // Fit Nova

        // User Shortcuts
        public DbSet<UserShortcut> UserShortcuts { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            

            // Global Filters
            builder.Entity<ApplicationDbUser>().HasQueryFilter(c => !c.IsDeleted);
            builder.Entity<Category>().HasQueryFilter(c => !c.IsDeleted);
            builder.Entity<SubCategory>().HasQueryFilter(c => !c.IsDeleted);

            builder.Entity<ApplicationDbUser>().HasQueryFilter(c => !c.IsBlocked);

            builder.Entity<Room>().HasQueryFilter(c => !c.IsDeleted);

            builder.Entity<Country>().HasQueryFilter(c => !c.isDeleted);
            builder.Entity<District>().HasQueryFilter(c => !c.isDeleted);

            // Configure table names
            builder.Entity<District>().ToTable("District");

            builder.Entity<RolePermission>().HasKey(pr => new { pr.RoleId, pr.PermissionId });

            builder.Entity<RolePermission>()
                .HasOne(p => p.Role)
                .WithMany()
                .HasForeignKey(p => p.RoleId);

            builder.Entity<RolePermission>()
                .HasOne(p => p.Permission)
                .WithMany()
                .HasForeignKey(p => p.PermissionId);

            //Seeds

            //builder.Entity<Permission>().HasData(
            //   new Permission { Id = 1, Module = Module.Category, Action = ActionType.Read },
            //   new Permission { Id = 2, Module = Module.Category, Action = ActionType.Add },
            //   new Permission { Id = 3, Module = Module.City, Action = ActionType.Update },
            //   new Permission { Id = 4, Module = Module.City, Action = ActionType.Delete },
            //   new Permission { Id = 5, Module = Module.SubCategory, Action = ActionType.Read }
            // );


            //Fluent API
            #region Fluent API
            // Apply all configurations
            builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly); 
            #endregion
        }
    }
}
