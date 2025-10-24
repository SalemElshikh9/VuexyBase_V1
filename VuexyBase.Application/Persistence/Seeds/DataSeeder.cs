using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VuexyBase.Domain.Entities.Authorization;
using VuexyBase.Domain.Entities.Identities;
using VuexyBase.Domain.Enums.Authorization;
using VuexyBase.Domain.Enums.Identities;
using System.Linq;

namespace VuexyBase.Application.Persistence.Seeds
{
    public class DataSeeder
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationDbUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public DataSeeder(ApplicationDbContext context, UserManager<ApplicationDbUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task SeedAsync()
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                await SeedRolesAsync();
                await SeedUsersAsync();
                await SeedPermissionsAsync();
                await SeedRolePermissionsAsync();
                await SeedAppInfoAsync();
                await SeedSettingsAsync();
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw new Exception($"Seeding failed: {ex.Message}", ex);
            }
        }

        private async Task SeedRolesAsync()
        {
            // Seed roles only if they don't exist
            foreach (var roleName in Enum.GetNames(typeof(Roles)))
            {
                if (!await _roleManager.RoleExistsAsync(roleName))
                {
                    var result = await _roleManager.CreateAsync(new IdentityRole(roleName));
                    if (!result.Succeeded)
                    {
                        throw new Exception($"Failed to create role {roleName}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                    }
                }
            }
        }

        private async Task SeedUsersAsync()
        {
            foreach (var user in DefaultSeed.SeedingUsers())
            {
                // Seed users only if they don't exist
                if (!await _context.Users.AnyAsync(x => x.Email == user.Email!))
                {
                    var createResult = await _userManager.CreateAsync(user, "123456");
                    if (!createResult.Succeeded)
                    {
                        throw new Exception($"Failed to create user {user.Email}: {string.Join(", ", createResult.Errors.Select(e => e.Description))}");
                    }
                    
                    var roleResult = await _userManager.AddToRoleAsync(user, Roles.Admin.ToString());
                    if (!roleResult.Succeeded)
                    {
                        throw new Exception($"Failed to add role to user {user.Email}: {string.Join(", ", roleResult.Errors.Select(e => e.Description))}");
                    }
                }
            }
        }

        private async Task SeedAppInfoAsync()
        {
            if (!await _context.AppInfos.AnyAsync())
            {
                await _context.AppInfos.AddAsync(DefaultSeed.SeedingAppInfos());
            }
        }

        private async Task SeedSettingsAsync()
        {
            if (!await _context.Settings.AnyAsync())
            {
                await _context.Settings.AddAsync(DefaultSeed.SeedingSettings());
            }
        }

        private async Task SeedPermissionsAsync()
        {
            if (!await _context.Permissions.AnyAsync())
            {
                await _context.Permissions.AddRangeAsync(DefaultSeed.SeedingPermissions());
            }
        }

        private async Task SeedRolePermissionsAsync()
        {
            

            // Example: Admin role gets all permissions
            var adminRole = await _roleManager.FindByNameAsync(Roles.Admin.ToString());
            if (adminRole != null)
            {
                var allPermissions = await _context.Permissions.ToListAsync();

                foreach (var perm in allPermissions)
                {
                    var exists = await _context.RolePermissions
                        .AnyAsync(rp => rp.RoleId == adminRole.Id && rp.PermissionId == perm.Id);

                    if (!exists)
                    {
                        _context.RolePermissions.Add(new RolePermission
                        {
                            RoleId = adminRole.Id,
                            PermissionId = perm.Id
                        });
                    }
                }
            }

            var subAdminRole = await _roleManager.FindByNameAsync(Roles.SubAdmin.ToString());
            if (subAdminRole != null)
            {
                var subAdminPermissions = await _context.Permissions
                    .Where(p => p.Module == Module.Category &&
                                (p.Action == ActionType.Read || p.Action == ActionType.Add))
                    .ToListAsync();

                foreach (var perm in subAdminPermissions)
                {
                    var exists = await _context.RolePermissions
                        .AnyAsync(rp => rp.RoleId == subAdminRole.Id && rp.PermissionId == perm.Id);

                    if (!exists)
                    {
                        _context.RolePermissions.Add(new RolePermission
                        {
                            RoleId = subAdminRole.Id,
                            PermissionId = perm.Id
                        });
                    }
                }
            }

        }

    }
}
