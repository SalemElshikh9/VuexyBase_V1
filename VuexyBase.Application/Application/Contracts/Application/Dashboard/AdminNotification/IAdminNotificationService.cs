using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VuexyBase.Application.Application.ViewModels.AdminNotification;

namespace VuexyBase.Application.Application.Contracts.Application.Dashboard.AdminNotification
{
    public interface IAdminNotificationService
    {
        Task<List<AdminNotificationViewModel>> GetAdminNotifications(int length = 50);
        Task<int> NotSeenNotificationsNumber();

        Task<bool> MarkAllAsRead();

        Task<bool> Delete(int id);
        Task<bool> ToggleReadStatus(int id);
    }
}
