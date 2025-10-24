using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VuexyBase.Application.Application.ViewModels.Category;
using VuexyBase.Application.Application.ViewModels.MainCategory;
using VuexyBase.Application.Application.ViewModels;

namespace VuexyBase.Application.Application.Contracts.Application.Dashboard.MainCategories;
public interface IMainCategoryService
{
    Task<BaseResponse<int>> CreateCategory(AddCategoryViewModel model);
    Task<BaseResponse<bool>> EditCategory(EditCategoryViewModel model);
    Task<BaseResponse<bool>> DeleteCategory(int id);
    Task<BaseResponse<bool>> ChangeStatus(int id);
    Task<BaseResponse<EditCategoryViewModel>> GetCategoryForEdit(int id);

}
