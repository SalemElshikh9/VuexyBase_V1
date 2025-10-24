using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VuexyBase.Application.Application.Common.Results;
using VuexyBase.Application.Application.ViewModels.Sliders;

namespace VuexyBase.Application.Application.Contracts.Application.Dashboard.Sliders
{
    public interface ISliderService
    {
        Task<ListResultViewModel<SlidersViewModel>> GetSliders();
        Task<ListResultViewModel<SlidersViewModel>> FilterSliders(int length = 10,  string status = "");
        Task<bool> CreateSlider(AddSliderViewModel input);
        Task<bool> EditSlider(UpdateSliderViewModel input);
        Task<bool> ChangeStatus(int id);
        Task<bool> DeleteSlider(int id);
    }
}
