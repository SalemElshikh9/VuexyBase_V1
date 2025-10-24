using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VuexyBase.Application.Application.Common.Results;
using VuexyBase.Application.Application.ViewModels.FAQ;

namespace VuexyBase.Application.Application.Contracts.Application.Dashboard.FAQs
{
    public interface IFAQService
    {
        Task<ListResultViewModel<FAQViewModel>> GetFAQs();
        Task<ListResultViewModel<FAQViewModel>> FilterFAQs(int length = 10, string search = "", string status = "");
        Task<bool> Create(AddFAQViewModel input);
        Task<bool> Edit(UpdateFAQViewModel input);
        Task<bool> ChangeStatus(int id);
        Task<bool> Delete(int id);
    }
}
