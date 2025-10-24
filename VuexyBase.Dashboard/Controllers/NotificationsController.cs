using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.Notification;
using VuexyBase.Application.Application.ViewModels.Notifications;

namespace VuexyBase.Dashboard.Controllers
{
    public class NotificationsController : Controller
    {
        private readonly INotificationService _notificationService;
        private readonly IStringLocalizer Localization;

        public NotificationsController(INotificationService notificationService, IStringLocalizer localization)
        {
            _notificationService = notificationService;
            Localization = localization;
        }

        public async Task<IActionResult> Index()
        {
            var notification = await _notificationService.GetNotifications();
            return View(notification);
        }

        [HttpGet]
        public async Task<IActionResult> GetTablePartial()
        {
            var notification = await _notificationService.GetNotifications();
            return PartialView("_NotificationsTablePartial", notification);
        }

        [HttpGet]
        public async Task<IActionResult> Filter(int length, string search)
        {
            var notification = await _notificationService.FilterNotifications(length, search);

            ViewData["SelectedLength"] = length;
            ViewData["SearchText"] = search;

            ViewData["FilterActionUrl"] = Url.Action("Filter", "Notifications");
            ViewData["AddButtonText"] = Localization["SendNewNotification"];
            ViewData["AddButtonTarget"] = "#offcanvasAddData";
            ViewData["ShowStatusFilter"] = true;
            ViewData["ShowAddButton"] = true;

            return PartialView("_NotificationsTablePartial", notification);
        }

        public IActionResult SendNotify()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
                var users = await _notificationService.GetUsers();
                return Ok(new { key = 1, users });
        }

        [HttpGet]
        public async Task<IActionResult> GetProviders()
        {
                var providers = await _notificationService.GetProviders();
                return Ok(new { key = 1, providers });
        }

        [HttpPost]
        public async Task<IActionResult> Send(string msg, string employees, string providers)
        {
            try
            {
                var result = await _notificationService.Send(msg, employees, providers);
                
                if (result)
                {
                    return Ok(new { success = true, message = "تم إرسال الإشعار بنجاح" });
                }
                else
                {
                    return BadRequest(new { success = false, message = "فشل في إرسال الإشعار" });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "حدث خطأ أثناء إرسال الإشعار", error = ex.Message });
            }
        }
    }
}
