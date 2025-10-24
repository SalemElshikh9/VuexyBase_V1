using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using NPOI.SS.Formula.Functions;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.Auth;
using VuexyBase.Application.Application.ViewModels.Auth;
using VuexyBase.Application.Common.Results;
using VuexyBase.Domain.Common;

namespace VuexyBase.Dashboard.Controllers
{
    public class DashboardAuthController : Controller
    {
        private readonly IAuthService _authService;

        public DashboardAuthController(IAuthService authService)
        {
            _authService = authService;
        }



        [AllowAnonymous]
        public async Task<IActionResult> Login()
        {
            var successMessage = TempData["ToastMessage"];
            var toastrType = TempData["ToastType"];

            if (successMessage != null)
            {
                ViewData["ToastMessage"] = successMessage.ToString();
                ViewData["ToastType"] = toastrType.ToString();
            }

            return View();
        }



        [HttpPost]
        //[SwaggerDocumentation(typeof(LoginViewModel), "User authentication endpoint")]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _authService.Login(model);

            if (result.StatusCode == StatusCodes.Status200OK)
            {
                TempData["ToastMessage"] = result.Message;
                return RedirectToAction("Index", "Home");
            }

            TempData["ToastMessage"] = result.Message;
            TempData["ToastType"] = "danger";

            //return RedirectToAction("Login");
            return View();

        }

        public async Task<IActionResult> ForgetPassword()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> ForgetPassword(string email)
        {

            var result = await _authService.ForgetPassword(email);

            if (result.StatusCode == StatusCodes.Status200OK)
            {
                TempData["ToastMessage"] = result.Message;
                return RedirectToAction("VerifyCode" ,new {email});
            }

            TempData["ToastMessage"] = result.Message;
            TempData["ToastType"] = "danger";

            return RedirectToAction("ForgetPassword");

        }


        [HttpPost]
        public async Task<IActionResult> ForgetPasswordSms(string phoneNumber)
        {
            var result = await _authService.ForgetPasswordSms(phoneNumber);

            if (result.StatusCode == StatusCodes.Status200OK)
            {
                TempData["ToastMessage"] = result.Message;
                return RedirectToAction("VerifyCode", new { phoneNumber });
            }

            TempData["ToastMessage"] = result.Message;
            TempData["ToastType"] = "danger";

            return RedirectToAction("ForgetPassword");
        }
        [AllowAnonymous]
        public async Task<IActionResult> VerifyCode(string? email,string? phoneNumber)
        {
            ViewBag.Email = email;
            ViewBag.PhoneNumber = phoneNumber;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyCode(string? email, string? phoneNumber, string code)
        {
            if (email == null && phoneNumber == null)
            {
                TempData["ToastMessage"] = "EmailOrPhoneRequired";
                TempData["ToastType"] = "danger";
                return View();
            }
            else if (email == null)
            {
                // Handle phone number case - get email from phone
                var emailFromPhone = await _authService.GetEmailByPhoneNumber(phoneNumber);
                if (emailFromPhone != null)
                {
                    email = emailFromPhone;
                }
            }

            var result = await _authService.VerifyCode(email, code);

            if (result.StatusCode == StatusCodes.Status200OK)
            {
                TempData["ToastMessage"] = result.Message;
                TempData["ToastType"] = "success";
                return RedirectToAction("ResetPassword", new { email });
            }

            TempData["ToastMessage"] = result.Message;
            TempData["ToastType"] = "danger";
            ViewBag.Email = email;
            ViewBag.PhoneNumber = phoneNumber;
            return View();
        }



        public async Task<IActionResult> ResetPassword(string email)
        {
            var successMessage = TempData["ToastMessage"];
            var toastrType = TempData["ToastType"] = "success";

            if (successMessage != null)
            {
                ViewData["ToastMessage"] = successMessage.ToString();
                ViewData["ToastType"] = toastrType.ToString();
            }

            ViewBag.Email = email;
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> ResetPassword(string email , string newPassword)
        {
            email = email.Trim().ToLower();
            var result = await _authService.ResetPassword(email ,newPassword);

            if (result.StatusCode == StatusCodes.Status200OK)
            {
                TempData["ToastMessage"] = result.Message;
                TempData["ToastType"] = "success";

                return RedirectToAction("Login");
            }

            TempData["ToastMessage"] = result.Message;
            TempData["ToastType"] = "danger";

            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> ResendCode(string? email, string? phoneNumber)
        {
            if (string.IsNullOrEmpty(email) && string.IsNullOrEmpty(phoneNumber))
            {
                return Json(new { success = false, message = "Email or phone number is required" });
            }

            Result<bool> result;

            if (!string.IsNullOrEmpty(email))
            {
                // Resend email verification code
                result = await _authService.ForgetPassword(email);
            }
            else
            {
                // Resend SMS verification code
                result = await _authService.ForgetPasswordSms(phoneNumber);
            }

            if (result.StatusCode == StatusCodes.Status200OK)
            {
                return Json(new { success = true, message = result.Message });
            }

            return Json(new { success = false, message = result.Message });
        }


        public async Task<IActionResult> Logout()
        {
            var result = await _authService.Logout();

            return RedirectToAction("Login" , "DashboardAuth");
        }

    }
}
