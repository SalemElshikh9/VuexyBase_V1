using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VuexyBase.Application.Application.Common.Results;
using VuexyBase.Application.Application.ViewModels.SystemUsers;

namespace VuexyBase.Application.Application.Contracts.Application.Dashboard.SystemUsers
{
    public interface ISystemUserService
    {
        Task<bool> ChangeStatus(string id);
        Task<bool> CreateSystemUser(AddSystemUserViewModel input);
        List<SelectListItem> GetAllRoles();
        Task<bool> DeleteSystemUser(string id);

        Task<bool> EditSystemUser(UpdateSystemUserViewModel input);

        Task<ListResultViewModel<SystemUserViewModel>> FilterUser(int length = 10, string search = "", string status = "");
        Task<ListResultViewModel<int>> GetSystemUsersStatusNumber();
        Task<(IEnumerable<SystemUserViewModel> Items, int Total, int Filtered)> GetSystemUsersPagedAsync(int start, int length, string? search, string? status, string? orderColumn, string? orderDirection);
    }
}
