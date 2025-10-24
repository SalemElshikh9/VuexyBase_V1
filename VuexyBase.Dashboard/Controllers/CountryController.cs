using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.Country;
using VuexyBase.Application.Application.ViewModels;
using VuexyBase.Application.Application.ViewModels.Country;

namespace VuexyBase.Dashboard.Controllers
{
    public class CountryController : Controller
    {
        private readonly ICountryService _countryService;
        private readonly IStringLocalizer _localizer;

        public CountryController(ICountryService countryService, IStringLocalizer localizer)
        {
            _countryService = countryService;
            _localizer = localizer;
        }

        // GET: Country
        public IActionResult Index()
        {
            return View();
        }

        // GET: Country/Create
        public IActionResult Create()
        {
            return PartialView("_Create", new AddCountryViewModel());
        }

        // POST: Country/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AddCountryViewModel model)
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

                var result = await _countryService.CreateCountry(model);
                
                if (!result.IsSuccess)
                {
                    return Json(BaseResponse.Fail(result.Message));
                }

                return Json(BaseResponse<int>.Success(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                return Json(BaseResponse.Fail(_localizer["An_Error_Occurred_While_Creating_Country"].Value));
            }
        }

        // GET: Country/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var result = await _countryService.GetCountryForEdit(id);
            
            if (!result.IsSuccess)
            {
                return Json(BaseResponse.Fail(result.Message));
            }

            return PartialView("_Edit", result.Data);
        }

        // POST: Country/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditCountryViewModel model)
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

                var result = await _countryService.EditCountry(model);
                
                if (!result.IsSuccess)
                {
                    return Json(BaseResponse.Fail(result.Message));
                }

                return Json(BaseResponse<bool>.Success(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                return Json(BaseResponse.Fail(_localizer["An_Error_Occurred_While_Updating_Country"].Value));
            }
        }

        // POST: Country/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _countryService.DeleteCountry(id);
                
                if (!result.IsSuccess)
                {
                    return Json(BaseResponse.Fail(result.Message));
                }

                return Json(BaseResponse<bool>.Success(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                return Json(BaseResponse.Fail(_localizer["An_Error_Occurred_While_Deleting_Country"].Value));
            }
        }

        // POST: Country/ChangeState/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeState(int id)
        {
            try
            {
                var result = await _countryService.ChangeState(id);
                
                if (!result.IsSuccess)
                {
                    return Json(BaseResponse.Fail(result.Message));
                }

                return Json(BaseResponse<bool>.Success(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                return Json(BaseResponse.Fail(_localizer["An_Error_Occurred_While_Changing_Country_State"].Value));
            }
        }
    }
}
