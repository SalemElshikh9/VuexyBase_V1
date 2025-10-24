using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.SubCategory;
using VuexyBase.Application.Application.ViewModels.SubCategory;
using VuexyBase.Application.Application.ViewModels;

namespace VuexyBase.Dashboard.Controllers
{
    public class SubCategoryController : Controller
    {
        private readonly ISubCategoryService _subCategoryService;
        private readonly IStringLocalizer _localizer;

        public SubCategoryController(ISubCategoryService subCategoryService, IStringLocalizer localizer)
        {
            _subCategoryService = subCategoryService;
            _localizer = localizer;
        }

        // GET: SubCategory
        public IActionResult Index()
        {
            return View();
        }

        // GET: SubCategory/Create
        public async Task<IActionResult> Create()
        {
            var model = new AddSubCategoryViewModel();
            model.MainCategories = await _subCategoryService.GetMainCategoriesForDropdown();
            return PartialView("_Create", model);
        }

        // POST: SubCategory/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AddSubCategoryViewModel model)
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

                var result = await _subCategoryService.CreateSubCategory(model);
                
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

        // GET: SubCategory/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var result = await _subCategoryService.GetSubCategoryForEdit(id);
            
            if (!result.IsSuccess)
            {
                return Json(BaseResponse.Fail(result.Message));
            }

            // تحميل قائمة الأقسام الرئيسية
            result.Data.MainCategories = await _subCategoryService.GetMainCategoriesForDropdown();
            return PartialView("_Edit", result.Data);
        }

        // POST: SubCategory/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditSubCategoryViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var firstError = ModelState.Values.SelectMany(v => v.Errors).FirstOrDefault();
                return Json(BaseResponse.Fail(firstError?.ErrorMessage ?? _localizer["InvalidData"].Value));
            }

            try
            {
                var result = await _subCategoryService.EditSubCategory(model);
                
                if (result.IsSuccess)
                {
                    return Json(BaseResponse<bool>.Success(result.Data, result.Message));
                }
                else
                {
                    return Json(BaseResponse.Fail(result.Message));
                }
            }
            catch (Exception)
            {
                return Json(BaseResponse.Fail(_localizer["UnexpectedError"].Value));
            }
        }

        // POST: SubCategory/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _subCategoryService.DeleteSubCategory(id);
            
            if (result.IsSuccess)
            {
                return Json(BaseResponse.Success(result.Message));
            }
            else
            {
                return Json(BaseResponse.Fail(result.Message));
            }
        }

        // POST: SubCategory/ChangeState/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeState(int id)
        {
            var result = await _subCategoryService.ChangeStatus(id);
            
            if (result.IsSuccess)
            {
                return Json(BaseResponse.Success(result.Message));
            }
            else
            {
                return Json(BaseResponse.Fail(result.Message));
            }
        }
    }
}