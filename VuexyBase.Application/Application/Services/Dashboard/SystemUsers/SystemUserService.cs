using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VuexyBase.Application.Application.Common.Helpers;
using VuexyBase.Application.Application.Common.Results;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.SystemUsers;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.User;
using VuexyBase.Application.Application.ViewModels.Client;
using VuexyBase.Application.Application.ViewModels.SubCategory;
using VuexyBase.Application.Application.ViewModels.SystemUsers;
using VuexyBase.Application.Application.ViewModels.User;
using VuexyBase.Application.Persistence;
using VuexyBase.Dashboard.ViewModels.User;
using VuexyBase.Domain.Entities.Identities;
using VuexyBase.Domain.Enums.Helper;
using VuexyBase.Domain.Enums.Identities;

namespace VuexyBase.Application.Application.Services.Dashboard.SystemUsers
{
    public class SystemUserService : ISystemUserService
    {
        private readonly ApplicationDbContext db;
        private readonly IHostingEnvironment _hostingEnvironment;
        private readonly UserManager<ApplicationDbUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public SystemUserService(ApplicationDbContext db, IHostingEnvironment hostingEnvironment, UserManager<ApplicationDbUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            this.db = db;
            _hostingEnvironment = hostingEnvironment;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<bool> ChangeStatus(string id)
        {
            var user = await db.Users.FindAsync(id);

            if (user is null)
                return false;

            user.IsActive = !user.IsActive;
            try
            {
                db.Users.Update(user);
                await db.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        //public async Task<bool> CreateSystemUser(AddSystemUserViewModel input)
        //{
        //    var user = new ApplicationDbUser
        //    {
        //        User_Name = input.Name,
        //        Email = input.Email,
        //        PhoneNumber = input.Phone,
        //        UserName = input.Email, // Identity requires this
        //        CreationDate = DateTime.UtcNow,
        //        IsActive = true,
        //        IsDeleted = false,
        //        VerificationCode = "1234" ,
        //        UserType = UserType.Admin,
        //        ProfileImage = input.Image != null ? UploadHelper.Upload(input.Image, (int)FileName.User, _hostingEnvironment) : null,

        //    };

        //    var result = await _userManager.CreateAsync(user, input.Password);

        //    if (!result.Succeeded)
        //        return false;

        //    var roleName = ((Roles)(input.RoleId)).ToString();

        //    // assign role
        //    if (!await _roleManager.RoleExistsAsync(roleName))
        //    {
        //        await _roleManager.CreateAsync(new IdentityRole(roleName));
        //    }
        //    await _userManager.AddToRoleAsync(user, roleName);

        //    return true;
        //}
        public async Task<bool> CreateSystemUser(AddSystemUserViewModel input)
        {
            var user = new ApplicationDbUser
            {
                User_Name = input.Name,
                Email = input.Email,
                PhoneNumber = input.Phone,
                UserName = input.Email,
                CreationDate = DateTime.UtcNow,
                IsActive = true,
                IsDeleted = false,
                VerificationCode = "1234",
                UserType = UserType.Admin,
                ProfileImage = input.Image != null ?
                    UploadHelper.Upload(input.Image, (int)FileName.User, _hostingEnvironment) : null,
            };

            var result = await _userManager.CreateAsync(user, input.Password);
            if (!result.Succeeded)
                return false;

            // Use selected role from the dropdown
            var roleName = input.RoleName;

            // Ensure role exists
            if (!await _roleManager.RoleExistsAsync(roleName))
                await _roleManager.CreateAsync(new IdentityRole(roleName));

            // Assign role to user
            await _userManager.AddToRoleAsync(user, roleName);

            return true;
        }


        public List<SelectListItem> GetAllRoles ()
        {
            return _roleManager.Roles
                .Select(r => new SelectListItem
                {
                    Value = r.Name,  
                    Text = r.Name
                })
                .ToList();
        }
        public async Task<bool> DeleteSystemUser(string id)
        {
            var user = await db.Users.FindAsync(id);

            if (user is null)
                return false;

            user.IsDeleted = true;

            try
            {
                await db.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;

            }
        }

        //public async Task<bool> EditSystemUser(UpdateSystemUserViewModel input)
        //{
        //    // Get user from UserManager (safer than db.Users.FindAsync)
        //    var user = await _userManager.FindByIdAsync(input.Id.ToString());

        //    if (user == null)
        //        return false;

        //    // Update user info
        //    user.User_Name = input.Name;
        //    user.Email = input.Email;
        //    user.PhoneNumber = input.Phone;
        //    user.ProfileImage = input.Image != null
        //        ? UploadHelper.Upload(input.Image, (int)FileName.User, _hostingEnvironment)
        //        : user.ProfileImage;

        //    try
        //    {
        //        // Update user basic fields
        //        var updateResult = await _userManager.UpdateAsync(user);

        //        if (!updateResult.Succeeded)
        //            return false;

        //        if (!string.IsNullOrWhiteSpace(input.Password))
        //        {
        //            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        //            var passwordResult = await _userManager.ResetPasswordAsync(user, token, input.Password);

        //            if (!passwordResult.Succeeded)
        //                return false;
        //        }

        //        var roleName = ((Roles)(input.RoleId)).ToString();
        //        if (!string.IsNullOrEmpty(roleName))
        //        {
        //            // Remove all old roles first
        //            var currentRoles = await _userManager.GetRolesAsync(user);
        //            if (currentRoles.Any())
        //                await _userManager.RemoveFromRolesAsync(user, currentRoles);

        //            // Ensure role exists
        //            if (!await _roleManager.RoleExistsAsync(roleName))
        //            {
        //                await _roleManager.CreateAsync(new IdentityRole(roleName));
        //            }

        //            // Add new role
        //            await _userManager.AddToRoleAsync(user, roleName);
        //        }

        //        return true;
        //    }
        //    catch
        //    {
        //        return false;
        //    }
        //}

        public async Task<bool> EditSystemUser(UpdateSystemUserViewModel input)
        {
            // Get user by ID
            var user = await _userManager.FindByIdAsync(input.Id.ToString());
            if (user == null)
                return false;

            // Update user fields
            user.User_Name = input.Name;
            user.Email = input.Email;
            user.PhoneNumber = input.Phone;
            user.ProfileImage = input.Image != null
                ? UploadHelper.Upload(input.Image, (int)FileName.User, _hostingEnvironment)
                : user.ProfileImage;

            // Update the user info in Identity
            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
                return false;

            // If password provided → reset it
            if (!string.IsNullOrWhiteSpace(input.Password))
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var passwordResult = await _userManager.ResetPasswordAsync(user, token, input.Password);
                if (!passwordResult.Succeeded)
                    return false;
            }

            // ✅ Handle role update
            if (!string.IsNullOrEmpty(input.RoleName))
            {
                // Remove existing roles
                var currentRoles = await _userManager.GetRolesAsync(user);
                if (currentRoles.Any())
                    await _userManager.RemoveFromRolesAsync(user, currentRoles);

                // Ensure the new role exists
                if (!await _roleManager.RoleExistsAsync(input.RoleName))
                    await _roleManager.CreateAsync(new IdentityRole(input.RoleName));

                // Assign the selected role
                await _userManager.AddToRoleAsync(user, input.RoleName);
            }

            return true;
        }

        public async Task<ListResultViewModel<SystemUserViewModel>> FilterUser(int length = 10, string search = "", string status = "")
        {
            var query = db.Users
                .Where(c => !c.IsDeleted && c.UserType== UserType.Admin);

            // Stats (before filtering by search or status)
            var activeNumber = await query.CountAsync(c => c.IsActive);
            var disabledNumber = await query.CountAsync(c => !c.IsActive);
            var totalNumber = await query.CountAsync();

            // Apply search filter
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(c => c.User_Name.Contains(search) || c.Email.Contains(search) || c.PhoneNumber.Contains(search));
            }

            // Apply status filter
            if (!string.IsNullOrWhiteSpace(status) && bool.TryParse(status, out bool isActiveStatus))
            {
                query = query.Where(c => c.IsActive == isActiveStatus);
            }

            // Materialize list; if length == 0, return all
            if (length > 0)
            {
                query = query.Take(length);
            }

            var filteredUsers = await query
                .Select(c => new SystemUserViewModel
                {
                    Id = c.Id,
                    Image = c.ProfileImage,
                    Name = c.User_Name,
                    Email = c.Email,
                    Phone = c.PhoneNumber,
                    IsActive = c.IsActive,
                    CreationDate = c.CreationDate,
                })
                .ToListAsync();

            return new ListResultViewModel<SystemUserViewModel>
            {
                ActiveCount = activeNumber,
                InactiveCount = disabledNumber,
                TotalCount = totalNumber,
                Items = filteredUsers
            };
        }

        public async Task<ListResultViewModel<int>> GetSystemUsersStatusNumber()
        {
            var users = db.Users
              .Where(m => !m.IsDeleted && m.UserType == UserType.Admin);
              

            var total = await users.CountAsync();
            var active = await users.CountAsync(x => x.IsActive);
            var inactive = total - active;



            return new ListResultViewModel<int>
            {
                Items = new List<int>(),
                TotalCount = total,
                ActiveCount = active,
                InactiveCount = inactive
            };
        }

        public async Task<(IEnumerable<SystemUserViewModel> Items, int Total, int Filtered)> GetSystemUsersPagedAsync(
            int start,
            int length,
            string? search,
            string? status,
            string? orderColumn,
            string? orderDirection)
        {
            var baseQuery = db.Users
                .Where(c => !c.IsDeleted && c.UserType == UserType.Admin);

            var totalCount = await baseQuery.CountAsync();

            if (!string.IsNullOrWhiteSpace(search))
            {
                baseQuery = baseQuery.Where(c => c.User_Name.Contains(search) || c.Email.Contains(search) || c.PhoneNumber.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(status) && bool.TryParse(status, out var isActive))
            {
                baseQuery = baseQuery.Where(c => c.IsActive == isActive);
            }

            var filteredCount = await baseQuery.CountAsync();

            // Sorting
            IOrderedQueryable<ApplicationDbUser>? ordered;
            switch (orderColumn?.ToLower())
            {
                case "name":
                    ordered = orderDirection?.ToLower() == "asc" 
                        ? baseQuery.OrderBy(c => c.User_Name)
                        : baseQuery.OrderByDescending(c => c.User_Name);
                    break;
                case "email":
                    ordered = orderDirection?.ToLower() == "asc" 
                        ? baseQuery.OrderBy(c => c.Email)
                        : baseQuery.OrderByDescending(c => c.Email);
                    break;
                case "isactive":
                    ordered = orderDirection?.ToLower() == "asc" 
                        ? baseQuery.OrderBy(c => c.IsActive)
                        : baseQuery.OrderByDescending(c => c.IsActive);
                    break;
                case "creationdate":
                default:
                    ordered = orderDirection?.ToLower() == "asc" 
                        ? baseQuery.OrderBy(c => c.CreationDate)
                        : baseQuery.OrderByDescending(c => c.CreationDate);
                    break;
            }

            //var items = await ordered
            //    .Skip(start)
            //    .Take(length)
            //    .Select(c => new SystemUserViewModel
            //    {
            //        Id = c.Id,
            //        Image = c.ProfileImage,
            //        Name = c.User_Name,
            //        Email = c.Email,
            //        Phone = c.PhoneNumber,
            //        IsActive = c.IsActive,

            //        CreationDate = c.CreationDate,

            //    })
            //    .ToListAsync

            var result = await ordered
                .Skip(start)
                .Take(length)
                .Select(c => new
                {
                    User = c,
                    RoleName = (
                        from ur in db.UserRoles
                        join r in db.Roles on ur.RoleId equals r.Id
                        where ur.UserId == c.Id
                        select r.Name
                    ).FirstOrDefault()
                })
                .ToListAsync();

            var items = result.Select(x =>
            {
                Enum.TryParse<Roles>(x.RoleName, out var role);
                
                // Debug: Log the role parsing
                System.Diagnostics.Debug.WriteLine($"RoleName from DB: '{x.RoleName}', Parsed Role: {role}, RoleId: {(int)role}");

                return new SystemUserViewModel
                {
                    Id = x.User.Id,
                    Image = x.User.ProfileImage,
                    Name = x.User.User_Name,
                    Email = x.User.Email,
                    Phone = x.User.PhoneNumber,
                    IsActive = x.User.IsActive,
                    CreationDate = x.User.CreationDate,
                    RoleId = (int)role,
                    RoleName = x.RoleName ,
                };
            }).ToList();


            return (items, totalCount, filteredCount);
        }

    }

}
