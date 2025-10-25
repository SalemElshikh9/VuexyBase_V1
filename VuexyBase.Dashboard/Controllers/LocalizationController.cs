using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Collections.Generic;
using System.Linq;

namespace VuexyBase.Dashboard.Controllers
{
    public class LocalizationController : Controller
    {
        private readonly IStringLocalizer _localizer;

        // تم تحديث المُنشئ (Constructor) ليقوم بحقن خدمة الترجمة
        public LocalizationController(IStringLocalizer localizer)
        {
            _localizer = localizer;
        }

        // --- هذه هي الدالة الحالية الخاصة بك لتبديل اللغة ---
        public IActionResult SetLanguage(string culture, string returnUrl = "/")
        {
            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1) });

            TempData["language"] = culture;
            return LocalRedirect(returnUrl);
        }

        // --- ✨ هذه هي الدالة الجديدة التي تمت إضافتها ---
        /// <summary>
        /// نقطة وصول API لجلب كل نصوص الترجمة التي يحتاجها ملف site.js
        /// </summary>
        [HttpGet("api/localization/get-js-strings")] // تحديد مسار الـ API
        public IActionResult GetJavaScriptStrings()
        {
            // القائمة المركزية لجميع المفاتيح التي يستخدمها JavaScript
            var jsKeys = new List<string> {
                "AddNewCategory", "Edit", "Delete", "Active", "Inactive", "ConfirmDelete",
                "YesDelete", "Cancel", "OperationFailed", "UnexpectedError", "Saving",
                "ConfirmStatusChange", "DoYouWantToDeactivate", "DoYouWantToActivate", "Yes",
                "Processing", "ShowEntries", "NoRecordsFound", "ShowingEntries", "ShowingEntriesEmpty",
                "FilteredFrom", "Search", "Loading", "First", "Last", "Next", "Previous",
                "DataLoadError", "FailedToLoadContent", "DeleteWarning", "PleaseSelectValidImage",
                "ImageSizeTooLarge", "Close", "OpenInNewTab", "Details", "CurrentImage", "EditCategory", "Cover",
                "All", "Status_Pending", "Status_Approved", "Status_Rejected", "Status_Unknown",
                "ConfirmCycleStatus", "InvalidFileExtension", "FileSizeTooLarge", "InvalidFileName", 
                "ValidationError", "Now", "Success", "Error", "SubCategoriesNumber",
                // مفاتيح إضافية للـ validation
                "Required", "MinLength", "MaxLength", "Email", "SaudiPhone", "IdentityNumber",
                "IBAN", "BankAccountNo", "GreaterThan", "ExclusiveBetween", "ConfirmNewPassowrd",
                // مفاتيح إضافية للواجهة
                "NameArRequired", "NameEnRequired", "InvalidName", "Category_Created_Successfully",
                "An_Error_Occurred_While_Creating_Category", "Category_Not_Found", "Category_Updated_Successfully",
                "An_Error_Occurred_While_Updating_Category", "Category_Deleted_Successfully", "Error_Deleting_Category",
                "Status_Changed_Successfully", "Error_Changing_Status", "Error_Fetching_Category_Details"
            };

            // تحويل قائمة المفاتيح إلى قاموس يحتوي على الترجمات الحالية
            var localizedStrings = jsKeys.ToDictionary(key => key, key => _localizer[key].Value);

            // إرجاع القاموس على شكل JSON
            return Ok(localizedStrings);
        }
    }
}