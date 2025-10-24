using VuexyBase.Application.Application.ViewModels;
using VuexyBase.Application.Application.ViewModels.Country;

namespace VuexyBase.Application.Application.Contracts.Application.Dashboard.Country
{
    public interface ICountryService
    {
        Task<BaseResponse<int>> CreateCountry(AddCountryViewModel model);
        Task<BaseResponse<bool>> EditCountry(EditCountryViewModel model);
        Task<BaseResponse<EditCountryViewModel>> GetCountryForEdit(int id);
        Task<BaseResponse<bool>> DeleteCountry(int id);
        Task<BaseResponse<bool>> ChangeState(int id);
    }
}
