using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.Category;
using VuexyBase.Application.Application.ViewModels.Category;
using VuexyBase.Application.Application.ViewModels.TrainingPackages;
using VuexyBase.Domain.Entities.General;

namespace VuexyBase.Dashboard.Controllers
{
    public class CategoryJsController : Controller
    {
        private readonly ICategoryService _categoryService;
        private readonly IStringLocalizer Localization;

        public CategoryJsController(ICategoryService categoryService, IStringLocalizer localization)
        {
            _categoryService = categoryService;
            Localization = localization;
        }
        public async Task<IActionResult> Index()
        {
            var categories = await _categoryService.GetAllCategories();
            return View(categories);
        }

        [HttpPost]
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AddCategoryViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return PartialView("_PartialAddCategory", model);
            }

            var result = await _categoryService.CreateCategory(model);

            if (result == false)
            {
                ModelState.AddModelError("", "An error occurred, re-adding the category");
                return PartialView("_PartialAddCategory", model);
            }
            return PartialView("_PartialAddCategory");
        }

        [HttpPost]
        public async Task<IActionResult> Edit(UpdateCategoryViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return PartialView("_PartialEditCategory", model);
            }

            var res = await _categoryService.EditCategory(model);

            if (res == false)
            {
                ModelState.AddModelError("", "An error occurred, re-editting the category");
                return PartialView("_PartialEditCategory", model);
            }
            return PartialView("_PartialEditCategory", new UpdateCategoryViewModel());
        }

       

        [HttpPatch]
        public async Task<IActionResult> Delete(int id)
        {
            var IsDeleted = await _categoryService.DeleteCategory(id);

            if (IsDeleted == false)
                return BadRequest(new { success = false, message = "Category not found or delete failed." });

            return Ok(new { success = true });


        }


        [HttpPost]
        public async Task<IActionResult> ChangeState(int id)
        {
            var newState = await _categoryService.ChangeStatus(id);

            if (newState is false)
                return BadRequest(new { success = false, message = "Category not found or update failed." });

            //return Json(new { success = true, isActive = newState });
            return Json(new { data = newState });

        }

        

        [HttpGet]
        public async Task<IActionResult> GetStats()
        {
            var summary = await _categoryService.GetCategoriesStatusNumber();
            return Json(new
            {
                totalCount = summary.TotalCount,
                activeCount = summary.ActiveCount,
                inactiveCount = summary.InactiveCount
            });
        }

        [HttpPost]
        public async Task<IActionResult> GetCategories()
        {
            var draw = int.TryParse(Request.Form["draw"], out var d) ? d : 1;
            var start = int.TryParse(Request.Form["start"], out var s) ? s : 0;
            var length = int.TryParse(Request.Form["length"], out var l) ? l : 10;
            var search = Request.Form["search[value]"].ToString();
            var status = Request.Form["status"].ToString();

            var orderColIndex = int.TryParse(Request.Form["order[0][column]"], out var oc) ? oc : 4;
            var orderDir = Request.Form["order[0][dir]"].ToString();

            string orderColumn = orderColIndex switch
            {
                1 => "NameAr",
                2 => "NameEn",
                3 => "IsActive",
                4 => "CreationDate",
                _ => "CreationDate"
            };

            var (items, total, filtered) = await _categoryService.GetCategoriesPagedAsync(start, length, search, status, orderColumn, orderDir);

            return Json(new
            {
                pagination = new
                {
                    draw,
                    recordsTotal = total,
                    recordsFiltered = filtered
                },
                result = items.Select(x => new
                {
                    id = x.Id,
                    nameAr = x.NameAr,
                    nameEn = x.NameEn,
                    image = x.Image,
                    isActive = x.IsActive,
                    creationDate = x.CreationDate.ToString("yyyy-MM-dd")
                })
            });
        }
    }
}
