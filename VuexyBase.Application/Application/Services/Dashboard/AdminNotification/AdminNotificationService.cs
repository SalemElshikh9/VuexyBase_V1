using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.AdminNotification;
using VuexyBase.Application.Application.ViewModels.AdminNotification;
using VuexyBase.Application.Persistence;

namespace VuexyBase.Application.Application.Services.Dashboard.AdminNotification
{
    public class AdminNotificationService : IAdminNotificationService
    {
        private readonly ApplicationDbContext _context;

        public AdminNotificationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<AdminNotificationViewModel>> GetAdminNotifications(int length = 50)
        {
            return await _context.AdminNotifications.OrderByDescending(x => x.CreationDate).Take(length)
                .Select(x => new AdminNotificationViewModel
                {
                    Id = x.Id ,
                    CreationDate = x.CreationDate,
                    IsSeen = x.IsSeen,
                    MessageAr = x.MessageAr,
                    MessageEn = x.MessageEn,
                    Type = x.Type
                }).ToListAsync();
        }
        public async Task<int> NotSeenNotificationsNumber()
        {
            return await _context.AdminNotifications.Where(n => n.IsSeen == false).CountAsync();
        }

        public async Task<bool> MarkAllAsRead()
        {
            try
            {
                await _context.AdminNotifications.Where(n => n.IsSeen == false)
               .ExecuteUpdateAsync(x => x.SetProperty(e => e.IsSeen, true));

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }


        }

        public async Task<bool> Delete(int id)
        {
            var notification =await _context.AdminNotifications.FindAsync(id);
            if (notification == null)
            {
                return false;
            }
            try
            {
                _context.AdminNotifications.Remove(notification);
                await _context.SaveChangesAsync();
                return true;

            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> ToggleReadStatus(int id)
        {
            var notification = await _context.AdminNotifications.FindAsync(id);
            if (notification == null)
            {
                return false;
            }
            try
            {
                notification.IsSeen = !notification.IsSeen;
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
