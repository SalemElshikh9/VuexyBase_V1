using Microsoft.AspNetCore.Mvc;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.Setting;
using VuexyBase.Application.Application.ViewModels.Profile;
using VuexyBase.Application.Application.ViewModels.Setting;

namespace VuexyBase.Dashboard.Controllers
{
    public class SettingController : Controller
    {
        private readonly ISettingService _settingService;

        public SettingController(ISettingService settingService)
        {
            _settingService = settingService;
        }

        public async Task<IActionResult> UpdateSetting(int? id)
        {
            var model = await _settingService.GetSetting(id);
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateSetting(SettingViewModel input)
        {
           if (ModelState.IsValid)
            {
                var result = await _settingService.UpdateSetting(input);
                
                if (result)
                    return RedirectToAction("Index", "Home");
            }
            return View(input);
        }
        public async Task<IActionResult> UpdateAppInfo(int? id)
        {
            var model = await _settingService.GetAppInfo(id);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateAppInfo(AppInfoViewModel input)
        {
            if (ModelState.IsValid)
            {
                var result = await _settingService.UpdateAppInfo(input);

                if (result)
                    return RedirectToAction("Index", "Home");
            }
            return View(input);
        }


        //[HttpPost]
        //public async Task<IActionResult> ChangePassowrd(ChangePasswordViewModel viewModel)
        //{

        //    var result = await _accountService.ChangePassword(viewModel);

        //    if (result)
        //    {
        //        TempData["ToastMessage"] = "Password Changed successfully";
        //        TempData["ToastType"] = "success";

        //        return RedirectToAction("Index");
        //    }
        //    else
        //    {
        //        TempData["ToastMessage"] = "Wrong Password";
        //        TempData["ToastType"] = "danger";

        //        return View(result);
        //    }
        //}

        //public async Task<IActionResult> AboutUs()
        //{
        //    return View();
        //}

        //public async Task<IActionResult> Commissions()
        //{
        //    return View();
        //}

        //public async Task<IActionResult> Connections()
        //{
        //    return View();
        //}

        public async Task<IActionResult> TermsAndUsePolicy()
        {
            return View();
        }
    }
}
