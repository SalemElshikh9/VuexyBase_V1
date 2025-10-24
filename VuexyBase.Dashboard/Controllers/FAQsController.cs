using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.FAQs;
using VuexyBase.Application.Application.ViewModels.FAQ;

namespace VuexyBase.Dashboard.Controllers
{
    public class FAQsController : Controller
    {
        private readonly IFAQService _fAQService;
        private readonly IStringLocalizer Localization;


        public FAQsController(IFAQService fAQService, IStringLocalizer localization)
        {
            _fAQService = fAQService;
            Localization = localization;
        }

        public async Task<IActionResult> Index()
        {
            var fAQs = await _fAQService.GetFAQs();
            return View(fAQs);
        }

        [HttpGet]
        public async Task<IActionResult> GetTablePartial()
        {
            var fAQs = await _fAQService.GetFAQs();
            return PartialView("_FAQsTablePartial", fAQs);
        }

        public IActionResult GetAddTablePartial()
        {
            return PartialView("_PartialAddFAQ", new AddFAQViewModel());

        }

        [HttpPost]
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AddFAQViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return PartialView("_PartialAddFAQ", model);
            }

            var result = await _fAQService.Create(model);

            if (result == false)
            {
                ModelState.AddModelError("", "An error occurred, re-adding the Question");
                return PartialView("_PartialAddFAQ", model);
            }
            return PartialView("_PartialAddFAQ");
        }


        public IActionResult GetEditTablePartial()
        {
            return PartialView("_PartialEditFAQ", new UpdateFAQViewModel());

        }

        [HttpPost]
        public async Task<IActionResult> Edit(UpdateFAQViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return PartialView("_PartialEditFAQ", model);
            }

            var res = await _fAQService.Edit(model);

            if (res == false)
            {
                ModelState.AddModelError("", "An error occurred, re-editting the package");
                return PartialView("_PartialEditFAQ", model);
            }
            return PartialView("_PartialEditFAQ", new UpdateFAQViewModel());
        }


        [HttpPatch]
        public async Task<IActionResult> Delete(int id)
        {
            var IsDeleted = await _fAQService.Delete(id);

            if (IsDeleted == false)
                return BadRequest(new { success = false, message = "Question not found or delete failed." });

            return Ok(new { success = true });


        }


        [HttpPost]
        public async Task<IActionResult> ChangeState(int id)
        {
            var newState = await _fAQService.ChangeStatus(id);

            if (newState is false)
                return BadRequest(new { success = false, message = "Question not found or update failed." });

            //return Json(new { success = true, isActive = newState });
            return Json(new { data = newState });

        }



        [HttpGet]
        public async Task<IActionResult> Filter(int length, string search, string status)
        {
            var fAQs = await _fAQService.FilterFAQs(length, search, status);

            ViewData["SelectedLength"] = length;
            ViewData["SearchText"] = search;
            ViewData["SelectedStatus"] = status;

            ViewData["FilterActionUrl"] = Url.Action("Filter", "FAQs");
            ViewData["AddButtonText"] = Localization["AddNewFAQ"];
            ViewData["AddButtonTarget"] = "#offcanvasAddData";
            ViewData["ShowStatusFilter"] = true;
            ViewData["ShowAddButton"] = true;

            return PartialView("_FAQsTablePartial", fAQs);

        }
    }
}
