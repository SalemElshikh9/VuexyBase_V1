using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VuexyBase.Application.Application.ViewModels.Setting;

namespace VuexyBase.Application.Application.Contracts.Application.Dashboard.Setting
{
    public interface ISettingService
    {
        Task<SettingViewModel> GetSetting(int? id);
        Task<bool> UpdateSetting(SettingViewModel input);

        Task<AppInfoViewModel> GetAppInfo(int? id);
        Task<bool> UpdateAppInfo(AppInfoViewModel input);
    }
}
