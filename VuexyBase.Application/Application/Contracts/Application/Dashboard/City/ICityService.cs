using Microsoft.AspNetCore.Mvc.Rendering;
using VuexyBase.Application.Application.ViewModels.City;
using VuexyBase.Application.Application.ViewModels;

namespace VuexyBase.Application.Application.Contracts.Application.Dashboard.City
{
    public interface ICityService
    {
        Task<BaseResponse<int>> CreateCity(AddCityViewModel model);
        Task<BaseResponse<bool>> EditCity(EditCityViewModel model);
        Task<BaseResponse<EditCityViewModel>> GetCityForEdit(int id);
        Task<BaseResponse<bool>> DeleteCity(int id);
        Task<BaseResponse<bool>> ChangeState(int id);
        Task<List<SelectListItem>> GetCountriesDropdown();
    }
}
