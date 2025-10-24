using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.MainCategories;
using VuexyBase.Application.Application.Services.Dashboard.MainCategory;
using VuexyBase.Application.Application.ViewModels.Category;
using VuexyBase.Application.Application.ViewModels;
using VuexyBase.Application.Application.ViewModels.MainCategory;

namespace VuexyBase.Dashboard.Controllers
{
    public class MainCategoryController : Controller
    {
        private readonly IMainCategoryService _mainCategoryService;
        private readonly IStringLocalizer _localizer;

        public MainCategoryController(IMainCategoryService mainCategoryService, IStringLocalizer localizer)
        {
            _mainCategoryService = mainCategoryService;
            _localizer = localizer;
        }

        // GET: MainCategory
        public IActionResult Index()
        {
            return View();
        }

        // GET: MainCategory/Create
        public IActionResult Create()
        {
            return PartialView("_Create", new AddCategoryViewModel());
        }

        // POST: MainCategory/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AddCategoryViewModel model)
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

                var result = await _mainCategoryService.CreateCategory(model);
                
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

        // GET: MainCategory/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var result = await _mainCategoryService.GetCategoryForEdit(id);
            
            if (!result.IsSuccess)
            {
                return Json(BaseResponse.Fail(result.Message));
            }

            return PartialView("_Edit", result.Data);
        }

        // POST: MainCategory/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditCategoryViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var firstError = ModelState.Values.SelectMany(v => v.Errors).FirstOrDefault();
                return Json(BaseResponse.Fail(firstError?.ErrorMessage ?? _localizer["InvalidData"].Value));
            }

            try
            {
                var result = await _mainCategoryService.EditCategory(model);
                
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

        // POST: MainCategory/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _mainCategoryService.DeleteCategory(id);
            
            if (result.IsSuccess)
            {
                return Json(BaseResponse.Success(result.Message));
            }
            else
            {
                return Json(BaseResponse.Fail(result.Message));
            }
        }

        // POST: MainCategory/ChangeState/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeState(int id)
        {
            var result = await _mainCategoryService.ChangeStatus(id);
            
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
