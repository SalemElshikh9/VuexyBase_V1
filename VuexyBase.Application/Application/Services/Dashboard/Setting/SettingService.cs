using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.Setting;
using VuexyBase.Application.Application.ViewModels.Setting;
using VuexyBase.Application.Persistence;

namespace VuexyBase.Application.Application.Services.Dashboard.More
{
    public class MoreService : ISettingService
    {
        private readonly ApplicationDbContext _context;

        public MoreService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<AppInfoViewModel> GetAppInfo(int? id)
        {
            if (id == null)
                return null;

            var appInfo = await _context.AppInfos.FindAsync(id);

            if (appInfo == null)
                return null;

            var model = new AppInfoViewModel
            {
                Id = appInfo.Id,
                TermsAndConditionsAr = appInfo.TermsAndConditionsAr,
                TermsAndConditionsEn = appInfo.TermsAndConditionsEn,
                AboutUsAr = appInfo.AboutUsAr,
                AboutUsEn = appInfo.AboutUsEn,
                PrivacyPolicyAr = appInfo.PrivacyPolicyAr,
                PrivacyPolicyEn = appInfo.PrivacyPolicyEn,
                CancellationPolicyAr = appInfo.CancellationPolicyAr,
                CancellationPolicyEn = appInfo.CancellationPolicyEn
            };
            return model;
        }

        public async Task<SettingViewModel> GetSetting(int? id)
        {
            if (id == null)
                return null;

            var setting = await _context.Settings.FindAsync(id);

            if (setting == null)
                return null;

            var model = new SettingViewModel
                {
                Id = setting.Id,
                Phone = setting.Phone,
                Email = setting.Email,
                Address = setting.Address,
                SenderName = setting.SenderName
            };
            return model;
        }

        public async Task<bool> UpdateAppInfo(AppInfoViewModel input)
        {
            var result = await _context.AppInfos.FindAsync(input.Id);
            if (result != null)
            {
                result.TermsAndConditionsAr = input.TermsAndConditionsAr;
                result.TermsAndConditionsEn = input.TermsAndConditionsEn;
                result.AboutUsAr = input.AboutUsAr;
                result.AboutUsEn = input.AboutUsEn;
                result.PrivacyPolicyAr = input.PrivacyPolicyAr;
                result.PrivacyPolicyEn = input.PrivacyPolicyEn;
                result.CancellationPolicyAr = input.CancellationPolicyAr;
                result.CancellationPolicyEn = input.CancellationPolicyEn;
            }
            try
            {
                _context.AppInfos.Update(result);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateSetting(SettingViewModel input)
        {
            var result = await _context.Settings.FindAsync(input.Id);
            if (result != null)
            {
                result.Phone = input.Phone;
                result.Email = input.Email;
                result.Address = input.Address;
                result.SenderName = input.SenderName;
            }
            try
            {
                _context.Settings.Update(result);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
