using Microsoft.AspNetCore.Mvc.Rendering;
using VuexyBase.Application.Application.ViewModels.SubCategory;
using VuexyBase.Application.Application.ViewModels;

namespace VuexyBase.Application.Application.Contracts.Application.Dashboard.SubCategory
{
    public interface ISubCategoryService
    {
        Task<BaseResponse<int>> CreateSubCategory(AddSubCategoryViewModel model);
        Task<BaseResponse<bool>> EditSubCategory(EditSubCategoryViewModel model);
        Task<BaseResponse<bool>> DeleteSubCategory(int id);
        Task<BaseResponse<bool>> ChangeStatus(int id);
        Task<BaseResponse<EditSubCategoryViewModel>> GetSubCategoryForEdit(int id);
        Task<List<SelectListItem>> GetMainCategoriesForDropdown();
    }
}