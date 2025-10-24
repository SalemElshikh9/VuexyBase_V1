using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VuexyBase.Application.Application.Common.Results;
using VuexyBase.Application.Application.ViewModels.SystemRoles;

namespace VuexyBase.Application.Application.Contracts.Application.Dashboard.SystemRoles
{
    public interface ISystemRoleService
    {
        Task<ListResultViewModel<RoleViewModel>> FilterRole(int length = 10, string search = "", string status = "");
        Task<EditRoleViewModel?> GetRoleToEdited(string id);
        Task<(bool IsSuccess, string ErrorMessage)> EditRole(EditRoleViewModel model);
        Task<(bool IsSuccess, string ErrorMessage)> AddRole(AddRoleViewModel model);

       
    }
}
