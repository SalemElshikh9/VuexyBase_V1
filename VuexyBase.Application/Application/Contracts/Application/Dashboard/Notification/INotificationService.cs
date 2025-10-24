using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VuexyBase.Application.Application.Common.Results;
using VuexyBase.Application.Application.ViewModels.Client;
using VuexyBase.Application.Application.ViewModels.MuscleGroups;
using VuexyBase.Application.Application.ViewModels.Notifications;

namespace VuexyBase.Application.Application.Contracts.Application.Dashboard.Notification
{
    public interface INotificationService
    {
        Task<List<NotificationsViewModel>> GetNotifications();
        Task<List<NotificationsViewModel>> FilterNotifications(int length = 10, string search = "");
        Task<List<UserForNotificationViewModel>> GetUsers();
        Task<List<UserForNotificationViewModel>> GetProviders();
        Task<bool> Send(string msg, string users, string providers);

    }
}
