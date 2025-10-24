using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VuexyBase.Application.Application.ViewModels.User;
using VuexyBase.Dashboard.ViewModels.User;

namespace VuexyBase.Application.Application.Contracts.Application.Dashboard.User
{
    public interface IUserService
    {
        Task<UserIndexViewModel> UserIndex();
        Task<UserIndexViewModel> FilterUser(int length = 10, string search = "", string status = "");
        Task<bool> CreateUser(AddUserViewModel input);
        Task<bool> EditUser(UpdateUserViewModel input);
        Task<bool> ChangeStatus(string id);
        Task<bool> DeleteUser(string id);
    }
}
