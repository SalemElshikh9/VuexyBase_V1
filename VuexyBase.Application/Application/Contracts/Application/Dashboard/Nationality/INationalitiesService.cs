using VuexyBase.Application.Application.Common.Results;
using VuexyBase.Application.Application.ViewModels.Nationalities;

namespace VuexyBase.Application.Application.Contracts.Application.Dashboard.FitNova
{
    public interface INationalitiesService
    {
        Task<ListResultViewModel<NationalitiesViewModel>> GetNationalities();
        Task<ListResultViewModel<NationalitiesViewModel>> FilterNationalities(int length = 10, string search = "", string status = "");
        Task<bool> CreateNationality(AddNationalityViewModel input);
        Task<bool> EditNationality(UpdateNationalityViewModel input);
        Task<bool> ChangeStatus(int id);
        Task<bool> DeleteNationality(int id);

        
    }
}
