using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.City;
using VuexyBase.Application.Application.ViewModels.City;
using VuexyBase.Application.Application.ViewModels;

namespace VuexyBase.Dashboard.Controllers
{
    public class CityController : Controller
    {
        private readonly ICityService _cityService;
        private readonly IStringLocalizer _localizer;

        public CityController(ICityService cityService, IStringLocalizer localizer)
        {
            _cityService = cityService;
            _localizer = localizer;
        }

        // GET: City
        public IActionResult Index()
        {
            return View();
        }

        // GET: City/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var countries = await _cityService.GetCountriesDropdown();
            var model = new AddCityViewModel();
            ViewBag.Countries = countries;
            return PartialView("_Create", model);
        }

        // POST: City/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AddCityViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var firstError = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .FirstOrDefault();
                    
                    var errorMessage = firstError?.ErrorMessage ?? _localizer["InvalidData"].Value;
                    
                    return Json(BaseResponse.Fail(errorMessage));
                }

                var result = await _cityService.CreateCity(model);
                
                if (result.IsSuccess)
                {
                    return Json(BaseResponse<int>.Success(result.Data, result.Message));
                }
                else
                {
                    return Json(BaseResponse.Fail(result.Message));
                }
            }
            catch (Exception ex)
            {
                return Json(BaseResponse.Fail(_localizer["UnexpectedError"].Value));
            }
        }

        // GET: City/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var result = await _cityService.GetCityForEdit(id);
            
            if (!result.IsSuccess)
            {
                return Json(BaseResponse.Fail(result.Message));
            }

            var countries = await _cityService.GetCountriesDropdown();
            ViewBag.Countries = countries;

            return PartialView("_Edit", result.Data);
        }

        // POST: City/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditCityViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var firstError = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .FirstOrDefault();
                    
                    var errorMessage = firstError?.ErrorMessage ?? _localizer["InvalidData"].Value;
                    
                    return Json(BaseResponse.Fail(errorMessage));
                }

                var result = await _cityService.EditCity(model);
                
                if (result.IsSuccess)
                {
                    return Json(BaseResponse<bool>.Success(result.Data, result.Message));
                }
                else
                {
                    return Json(BaseResponse.Fail(result.Message));
                }
            }
            catch (Exception ex)
            {
                return Json(BaseResponse.Fail(_localizer["UnexpectedError"].Value));
            }
        }

        // POST: City/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _cityService.DeleteCity(id);
                
                if (result.IsSuccess)
                {
                    return Json(BaseResponse.Success(result.Message));
                }
                else
                {
                    return Json(BaseResponse.Fail(result.Message));
                }
            }
            catch (Exception ex)
            {
                return Json(BaseResponse.Fail(_localizer["UnexpectedError"].Value));
            }
        }

        // POST: City/ChangeState/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeState(int id)
        {
            try
            {
                var result = await _cityService.ChangeState(id);
                
                if (result.IsSuccess)
                {
                    return Json(BaseResponse.Success(result.Message));
                }
                else
                {
                    return Json(BaseResponse.Fail(result.Message));
                }
            }
            catch (Exception ex)
            {
                return Json(BaseResponse.Fail(_localizer["UnexpectedError"].Value));
            }
        }
    }
}