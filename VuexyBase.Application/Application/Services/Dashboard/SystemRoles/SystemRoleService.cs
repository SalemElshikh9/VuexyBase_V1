using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VuexyBase.Application.Application.Common.Helpers;
using VuexyBase.Application.Application.Common.Results;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.SystemRoles;
using VuexyBase.Application.Application.ViewModels.SystemRoles;
using VuexyBase.Application.Application.ViewModels.SystemUsers;
using VuexyBase.Application.Persistence;
using VuexyBase.Domain.Entities.Authorization;
using VuexyBase.Domain.Entities.Identities;
using VuexyBase.Domain.Enums.Authorization;
using VuexyBase.Domain.Enums.Helper;
using VuexyBase.Domain.Enums.Identities;

namespace VuexyBase.Application.Application.Services.Dashboard.SystemRoles
{
    public class SystemRoleService : ISystemRoleService
    {
        private readonly ApplicationDbContext db;
        private readonly UserManager<ApplicationDbUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public SystemRoleService(ApplicationDbContext db, UserManager<ApplicationDbUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            this.db = db;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<ListResultViewModel<RoleViewModel>> FilterRole(int length = 10, string search = "", string status = "")
        {
            var query = db.Roles.AsQueryable();

            // Stats (before filtering by search or status)
            var activeNumber = await query.CountAsync();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(c => c.Name.Contains(search));
            }

            // Materialize list; if length == 0, return all
            if (length > 0)
            {
                query = query.Take(length);
            }

            var filteredroles = await query
                .Select(c => new RoleViewModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    UserCount = db.UserRoles.Count(ur => ur.RoleId == c.Id),
                    Users = db.UserRoles
                        .Where(ur => ur.RoleId == c.Id)
                        .Select(ur => new SystemUserViewModel
                        {
                            Id = ur.UserId,
                            Name = db.Users.FirstOrDefault(u => u.Id == ur.UserId).UserName,
                            Image = db.Users.FirstOrDefault(u => u.Id == ur.UserId).ProfileImage,
                        })
                        .ToList(),


                })
                .ToListAsync();

            return new ListResultViewModel<RoleViewModel>
            {
                ActiveCount = activeNumber,
                InactiveCount = 0,
                TotalCount = activeNumber,
                Items = filteredroles ,

            };
        }

        public async Task<EditRoleViewModel?> GetRoleToEdited(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null) return null;

            // Get role’s permissions
            var rolePermissions = await db.RolePermissions
                .Where(rp => rp.RoleId == role.Id)
                .Select(rp => rp.PermissionId)
                .ToListAsync();

            var selectedPermissions = await db.Permissions
                .Where(p => rolePermissions.Contains(p.Id))
                .Select(p => $"{p.Module}-{p.Action}")
                .ToListAsync();

            var vm = new EditRoleViewModel
            {
                Id = role.Id,
                RoleName = role.Name,
                SelectedPermissions = selectedPermissions,
                Modules = Enum.GetValues(typeof(Module)).Cast<Module>().ToList()
            };

            return vm;
        }

     
        public async Task<(bool IsSuccess, string ErrorMessage)> EditRole(EditRoleViewModel model)
        {
            try
            {
                var role = await _roleManager.FindByIdAsync(model.Id);
                if (role == null) return (false, "الصلاحية غير موجودة");

            // Check if role name already exists (excluding current role)
            var existingRole = await _roleManager.FindByNameAsync(model.RoleName);
            if (existingRole != null && existingRole.Id != model.Id)
            {
                return (false, "اسم الصلاحية موجود بالفعل");
            }

            // Update role name
            role.Name = model.RoleName;
            var updateResult = await _roleManager.UpdateAsync(role);
            if (!updateResult.Succeeded)
            {
                return (false, "حدث خطأ أثناء تحديث الصلاحية");
            }

            // Remove old permissions
            var oldPermissions = db.RolePermissions.Where(rp => rp.RoleId == role.Id);
            db.RolePermissions.RemoveRange(oldPermissions);

            // Add new permissions
            foreach (var permissionValue in model.SelectedPermissions)
            {
                var parts = permissionValue.Split('-');
                var module = Enum.Parse<Module>(parts[0]);
                var action = Enum.Parse<ActionType>(parts[1]);

                var permission = await db.Permissions
                    .FirstOrDefaultAsync(p => p.Module == module && p.Action == action);

                if (permission != null)
                {
                    db.RolePermissions.Add(new RolePermission
                    {
                        RoleId = role.Id,
                        PermissionId = permission.Id
                    });
                }
                else
                {
                    var newpermission = new Permission
                    {
                        Action = action,
                        Module = module,
                    };

                    await db.Permissions.AddAsync(newpermission);
                    await db.SaveChangesAsync();
                    await db.RolePermissions.AddAsync(new RolePermission
                    {
                        RoleId = role.Id,
                        PermissionId = newpermission.Id
                    });

                }
            }

            await db.SaveChangesAsync();
            return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, "حدث خطأ أثناء تحديث الصلاحية: " + ex.Message);
            }
        }

        public async Task<(bool IsSuccess, string ErrorMessage)> AddRole(AddRoleViewModel model)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"SystemRoleService.AddRole: Starting with role name: {model.RoleName}");
                
                // Check if role name already exists
                var existingRole = await _roleManager.FindByNameAsync(model.RoleName);
                if (existingRole != null)
                {
                    System.Diagnostics.Debug.WriteLine($"SystemRoleService.AddRole: Role already exists: {model.RoleName}");
                    return (false, "اسم الصلاحية موجود بالفعل");
                }

            // 1. Create the new role
            var role = new IdentityRole(model.RoleName);
            var result = await _roleManager.CreateAsync(role);

            if(!result.Succeeded)
            {
                return (false, "حدث خطأ أثناء إنشاء الصلاحية");
            }

            // 2. Map selected permissions
            foreach (var permissionValue in model.SelectedPermissions)
            {
                // permissionValue format: "Module-Action"
                var parts = permissionValue.Split('-');
                var module = Enum.Parse<Module>(parts[0]);
                var action = Enum.Parse<ActionType>(parts[1]);

                // Find PermissionId
                var permission = await db.Permissions
                    .FirstOrDefaultAsync(p => p.Module == module && p.Action == action);

                if (permission != null)
                {
                    db.RolePermissions.Add(new RolePermission
                    {
                        RoleId = role.Id,
                        PermissionId = permission.Id
                    });
                }
                else
                {
                    var newpermission = new Permission
                    {
                        Action = action,
                        Module = module,
                    };

                    await db.Permissions.AddAsync(newpermission);
                    await db.SaveChangesAsync();
                    await db.RolePermissions.AddAsync(new RolePermission
                    {
                        RoleId = role.Id,
                        PermissionId = newpermission.Id
                    });

                }
            }

                await db.SaveChangesAsync();
                System.Diagnostics.Debug.WriteLine($"SystemRoleService.AddRole: Successfully added role: {model.RoleName}");
                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"SystemRoleService.AddRole: Exception occurred - {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"SystemRoleService.AddRole: Stack trace - {ex.StackTrace}");
                return (false, "حدث خطأ أثناء إضافة الصلاحية: " + ex.Message);
            }
        }


        
    }
}
