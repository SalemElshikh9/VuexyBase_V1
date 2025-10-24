using Microsoft.AspNetCore.Mvc;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.AdminNotification;
using VuexyBase.Application.Application.Services.Dashboard.AdminNotification;

namespace VuexyBase.Dashboard.Controllers
{
    public class AdminNotificationController : Controller
    {
        private readonly IAdminNotificationService _service;

        public AdminNotificationController(IAdminNotificationService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _service.GetAdminNotifications(50));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            bool IsDeleted = await _service.Delete(id);
            return Json(new { data = IsDeleted });
        }

        [HttpPost]
        public async Task<IActionResult> MarkAllAsRead()
        {
            var result = await _service.MarkAllAsRead();
            return Json(result);
        }

        [HttpPost]
        public async Task<IActionResult> ToggleReadStatus(int id)
        {
            var result = await _service.ToggleReadStatus(id);
            return Json(new { data = result });
        }
    }
}
