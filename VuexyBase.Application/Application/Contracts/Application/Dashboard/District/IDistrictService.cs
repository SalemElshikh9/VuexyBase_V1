using Microsoft.AspNetCore.Mvc.Rendering;
using VuexyBase.Application.Application.ViewModels.District;
using VuexyBase.Application.Application.ViewModels;

namespace VuexyBase.Application.Application.Contracts.Application.Dashboard.District
{
    public interface IDistrictService
    {
        Task<BaseResponse<int>> CreateDistrict(AddDistrictViewModel model);
        Task<BaseResponse<bool>> EditDistrict(EditDistrictViewModel model);
        Task<BaseResponse<EditDistrictViewModel>> GetDistrictForEdit(int id);
        Task<BaseResponse<bool>> DeleteDistrict(int id);
        Task<BaseResponse<bool>> ChangeState(int id);
        Task<List<SelectListItem>> GetCitiesDropdown();
    }
}
