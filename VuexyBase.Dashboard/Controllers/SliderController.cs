using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.Sliders;
using VuexyBase.Application.Application.ViewModels.Nationalities;
using VuexyBase.Application.Application.ViewModels.Sliders;

namespace VuexyBase.Dashboard.Controllers
{
    public class SliderController : Controller
    {
        private readonly ISliderService _sliderService;
        private readonly IStringLocalizer Localization;

        public SliderController(ISliderService sliderService, IStringLocalizer localization)
        {
            _sliderService = sliderService;
            Localization = localization;
        }

        public async Task<IActionResult> Index()
        {
            var sliders = await _sliderService.GetSliders();
            return View(sliders);
        }

        [HttpGet]
        public async Task<IActionResult> GetTablePartial()
        {
            var sliders = await _sliderService.GetSliders();
            return PartialView("_SlidersTablePartial", sliders);
        }

        public IActionResult GetAddTablePartial()
        {
            return PartialView("_PartialAddSlider", new AddSliderViewModel());

        }

        [HttpPost]
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AddSliderViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return PartialView("_PartialAddSlider", model);
            }

            var result = await _sliderService.CreateSlider(model);

            if (result == false)
            {
                ModelState.AddModelError("", "An error occurred, re-adding the slider");
                return PartialView("_PartialAddSlider", model);
            }
            return PartialView("_PartialAddSlider");
        }


        public IActionResult GetEditTablePartial()
        {
            return PartialView("_PartialEditSlider", new UpdateSliderViewModel());

        }

        [HttpPost]
        public async Task<IActionResult> Edit(UpdateSliderViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return PartialView("_PartialEditSlider", model);
            }

            var res = await _sliderService.EditSlider(model);

            if (res == false)
            {
                ModelState.AddModelError("", "An error occurred, re-editting the slider");
                return PartialView("_PartialEditSlider", model);
            }
            return PartialView("_PartialEditSlider", new UpdateSliderViewModel());
        }


        [HttpPatch]
        public async Task<IActionResult> Delete(int id)
        {
            var IsDeleted = await _sliderService.DeleteSlider(id);

            if (IsDeleted == false)
                return BadRequest(new { success = false, message = "Slider not found or delete failed." });

            return Ok(new { success = true });


        }


        [HttpPost]
        public async Task<IActionResult> ChangeState(int id)
        {
            var newState = await _sliderService.ChangeStatus(id);

            if (newState is false)
                return BadRequest(new { success = false, message = "Slider not found or update failed." });

            //return Json(new { success = true, isActive = newState });
            return Json(new { data = newState });

        }



        [HttpGet]
        public async Task<IActionResult> Filter(int length, string status)
        {
            var slider = await _sliderService.FilterSliders(length, status);

            ViewData["SelectedLength"] = length;
            ViewData["SelectedStatus"] = status;
            ViewData["FilterActionUrl"] = Url.Action("Filter", "Slider");
            ViewData["AddButtonText"] = Localization["AddNewSlider"];
            ViewData["AddButtonTarget"] = "#offcanvasAddData";
            ViewData["ShowStatusFilter"] = true;
            ViewData["ShowAddButton"] = true;
            return PartialView("_SlidersTablePartial", slider);

        }
    }
}
