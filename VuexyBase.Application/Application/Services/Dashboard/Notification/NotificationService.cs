using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VuexyBase.Application.Application.Common.Results;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.Notification;
using VuexyBase.Application.Application.ViewModels.Client;
using VuexyBase.Application.Application.ViewModels.MuscleGroups;
using VuexyBase.Application.Application.ViewModels.Notifications;
using VuexyBase.Application.Persistence;
using VuexyBase.Domain.Entities.Notifications;
using VuexyBase.Domain.Enums.Identities;
using VuexyBase.Domain.Enums.Notifications;

namespace VuexyBase.Application.Application.Services.Dashboard.Notification
{
    public class NotificationService : INotificationService
    {
        private readonly ApplicationDbContext _context;

        public NotificationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<NotificationsViewModel>> FilterNotifications(int length = 10, string search = "")
        {
            var query = _context.DashboardNotifications.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(c => c.Message.Contains(search) || c.CreationDate.ToString().Contains(search));
            }

            // Take only needed items
            var filteredNotification = await query
                .Take(length)
                .Select(c => new NotificationsViewModel
                {
                   Text = c.Message,
                   TextDate = c.CreationDate,
                   UserNotifyCount = c.UsersCount,
                })
                .ToListAsync();
            return filteredNotification;
        }

        public async Task<List<NotificationsViewModel>> GetNotifications()
        {
            var notifications = await _context.DashboardNotifications.OrderByDescending(x => x.Id)
                .Select(n => new NotificationsViewModel
                {
                    Text = n.Message,
                    TextDate = n.CreationDate,
                    UserNotifyCount = n.UsersCount,
                }).ToListAsync();
            return notifications;
        }

        public async Task<List<UserForNotificationViewModel>> GetUsers()
        {
            var users = await _context.Users.Where(u => u.IsActive && u.UserType == UserType.Client && u.IsNotificationsAllowed)
                .Select(x => new UserForNotificationViewModel
                {
                    Id = x.Id,
                    Name = x.User_Name,
                    Image = x.ProfileImage
                }).ToListAsync();
            return users;
        }

        public async Task<List<UserForNotificationViewModel>> GetProviders()
        {
            var users = await _context.Users.Where(u => u.IsActive && u.UserType == UserType.Provider && u.IsNotificationsAllowed)
                .Select(x => new UserForNotificationViewModel
                {
                    Id = x.Id,
                    Name = x.User_Name,
                    Image = x.ProfileImage
                }).ToListAsync();
            return users;
        }

        public async Task<bool> Send(string msg, string users, string providers)
        {
            if (!string.IsNullOrEmpty(users) || !string.IsNullOrEmpty(providers))
            {
                var usersArr = string.IsNullOrEmpty(users)
                    ? Array.Empty<string>()
                    : users.Split(',', StringSplitOptions.RemoveEmptyEntries);

                var providersArr = string.IsNullOrEmpty(providers)
                    ? Array.Empty<string>()
                    : providers.Split(',', StringSplitOptions.RemoveEmptyEntries);

                var allIds = usersArr.Concat(providersArr).ToArray();

                var notifyUsers = allIds.Select(clientId => new UserNotification
                {
                    UserId = clientId,
                    MessageAr = msg,
                    MessageEn = msg,
                    Type = NotificationType.NotifyFromDashboard
                }).ToList();

                await _context.UserNotifications.AddRangeAsync(notifyUsers);

                // Send FCM only to unique user IDs (assumed by logic; adjust if needed)
                //if (usersArr.Any())
                //{
                //    await SendFCMToMutipleUsers(msg, usersArr, (int)NotifyType.NotifyFromDashboard);
                //}

                await _context.DashboardNotifications.AddAsync(new DashboardNotification
                {
                    Message = msg,
                    CreationDate = DateTime.UtcNow.AddHours(3),
                    UsersCount = allIds.Length,
                });
            }
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
