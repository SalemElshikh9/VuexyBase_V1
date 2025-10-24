using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using VuexyBase.Application.Application.Common.Helpers;
using VuexyBase.Application.Application.Common.Results;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.User;
using VuexyBase.Application.Application.ViewModels.Client;
using VuexyBase.Application.Application.ViewModels.User;
using VuexyBase.Application.Persistence;
using VuexyBase.Dashboard.ViewModels.User;
using VuexyBase.Domain.Constants;
using VuexyBase.Domain.Entities.Identities;
using VuexyBase.Domain.Enums.Helper;
using VuexyBase.Domain.Enums.Identities;

namespace VuexyBase.Application.Application.Services.Dashboard.User
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext db;
        private readonly IHostingEnvironment _hostingEnvironment;

        public UserService(ApplicationDbContext db, IHostingEnvironment hostingEnvironment)
        {
            this.db = db;
            _hostingEnvironment = hostingEnvironment;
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

        public async Task<bool> CreateUser(AddUserViewModel input)
        {
            var user = new ApplicationDbUser
            {
                User_Name = input.Name,
                Email = input.Email,
                PhoneNumber = input.Phone,
                ProfileImage = input.Image != null ? UploadHelper.Upload(input.Image, (int)FileName.User, _hostingEnvironment) : null,
                CreationDate = DateTime.UtcNow,
                IsActive = true,
                IsDeleted = false,
                VerificationCode = "1234",
                UserType = UserType.Client,
            };
            try
            {
                await db.Users.AddAsync(user);
                await db.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteUser(string id)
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

        public async Task<bool> EditUser(UpdateUserViewModel input)
        {
            var user = await db.Users.FindAsync(input.Id);

            if (user is null)
                return false;

            user.User_Name = input.Name;
            user.Email = input.Email;
            user.PhoneNumber = input.Phone;
            user.ProfileImage = input.Image != null ? UploadHelper.Upload(input.Image, (int)FileName.User, _hostingEnvironment) : user.ProfileImage;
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

        public async Task<UserIndexViewModel> FilterUser(int length = 10, string search = "", string status = "")
        {
            var query = db.Users
                .Where(c => !c.IsDeleted);

            // Stats (before filtering by search or status)
            var statics = new UserStaticsViewModel()
            {
                totalUserCount = await query.CountAsync(),
                totalActiveUsers = await query.Where(a => a.IsActive).CountAsync(),
                totalUnActiveUsers = await query.Where(a => !a.IsActive).CountAsync(),
            };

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
                        // Ensure a sensible default if length is missing or invalid
            if (length <= 0)
            {
                length = 10;
            }


            var filteredUsers = await query
                .Select(c => new UsersViewModel
                {
                    Id = c.Id,
                    Image = AppRoutes.LocalUrl + c.ProfileImage,
                    Name = c.User_Name,
                    Email = c.Email,
                    Phone = c.PhoneNumber,
                    IsActive = c.IsActive,
                    CreationDate = c.CreationDate,
                })
                .ToListAsync();

            var result = new UserIndexViewModel()
            {
                statics = statics,
                users = filteredUsers
            };
            return result;
        }

        public async Task<UserIndexViewModel> UserIndex()
        {
            var users = await db.Users
                                .ToListAsync();

            var statics = new UserStaticsViewModel()
            {
                totalUserCount = users.Count(),
                totalActiveUsers = users.Where(a => a.IsActive).Count(),
                totalUnActiveUsers = users.Where(a => !a.IsActive).Count(),
            };

            var allUsers = users.Select(u => new UsersViewModel()
            {
                Id = u.Id,
                Name = u.User_Name,
                Image = AppRoutes.LocalUrl + u.ProfileImage,
                Email = u.Email,
                Phone = u.PhoneNumber,
                IsActive = u.IsActive,
                CreationDate = u.CreationDate,
            }).ToList();

            var result = new UserIndexViewModel()
            {
                statics = statics,
                users = allUsers
            };

            return result;

        }
    }
}
