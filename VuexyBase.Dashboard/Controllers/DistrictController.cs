using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.District;
using VuexyBase.Application.Application.ViewModels.District;
using VuexyBase.Application.Application.ViewModels;

namespace VuexyBase.Dashboard.Controllers
{
    public class DistrictController : Controller
    {
        private readonly IDistrictService _districtService;
        private readonly IStringLocalizer _localizer;

        public DistrictController(IDistrictService districtService, IStringLocalizer localizer)
        {
            _districtService = districtService;
            _localizer = localizer;
        }

        // GET: District
        public IActionResult Index()
        {
            return View();
        }

        // GET: District/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Cities = await _districtService.GetCitiesDropdown();
            return PartialView("_Create", new AddDistrictViewModel());
        }

        // POST: District/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AddDistrictViewModel model)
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

                var result = await _districtService.CreateDistrict(model);
                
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

        // GET: District/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var result = await _districtService.GetDistrictForEdit(id);
            
            if (!result.IsSuccess)
            {
                return Json(BaseResponse.Fail(result.Message));
            }

            ViewBag.Cities = await _districtService.GetCitiesDropdown();
            return PartialView("_Edit", result.Data);
        }

        // POST: District/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditDistrictViewModel model)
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

                var result = await _districtService.EditDistrict(model);
                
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

        // POST: District/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _districtService.DeleteDistrict(id);
                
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

        // POST: District/ChangeState/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeState(int id)
        {
            try
            {
                var result = await _districtService.ChangeState(id);
                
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
