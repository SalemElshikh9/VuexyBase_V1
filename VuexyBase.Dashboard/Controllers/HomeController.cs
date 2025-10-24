using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using VuexyBase.Application.Application.Services;
using VuexyBase.Application.Application.ViewModels;

namespace VuexyBase.Dashboard.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IErrorService _errorService;

        public HomeController(ILogger<HomeController> logger, IErrorService errorService)
        {
            _logger = logger;
            _errorService = errorService;
        }

        public async Task<IActionResult> Index()
        {
            var successMessage = TempData["ToastMessage"];
            var toastrType = TempData["ToastType"] = "success";

            if (successMessage != null)
            {
                ViewData["ToastMessage"] = successMessage.ToString();
                ViewData["ToastType"] = toastrType.ToString();
            }

            return View();
        }

        [AllowAnonymous]
        public IActionResult AccessDenied(string returnUrl = null, string reason = null)
        {
            // Redirect to Error page with 403 status code instead of using AccessDenied view
            _logger.LogWarning("Access denied for user {UserId} to {ReturnUrl}. Reason: {Reason}", 
                User?.Identity?.Name ?? "Anonymous", returnUrl, reason);

            var errorId = Guid.NewGuid().ToString();
            return RedirectToAction("Error", new { statusCode = 403, errorId = errorId });
        }

        [AllowAnonymous]
        public IActionResult Error(int? statusCode = null, string errorId = null)
        {
            var actualStatusCode = statusCode ?? HttpContext.Response.StatusCode;
            var actualErrorId = errorId ?? Guid.NewGuid().ToString();
            var requestPath = HttpContext.Request.Path;

            _logger.LogError("Error {StatusCode} occurred. ErrorId: {ErrorId}, Path: {Path}", 
                actualStatusCode, actualErrorId, requestPath);

            var errorViewModel = _errorService.GetErrorInfo(actualStatusCode, actualErrorId, requestPath);
            
            return View(errorViewModel);
        }
    }
}
