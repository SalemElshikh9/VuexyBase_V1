using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using VuexyBase.Application.Application.Common.Helpers;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.Country;
using VuexyBase.Application.Application.ViewModels;
using VuexyBase.Application.Application.ViewModels.Country;
using VuexyBase.Application.Persistence;
using VuexyBase.Domain.Enums.Helper;
using VuexyBase.Domain.Constants;

namespace VuexyBase.Application.Application.Services.Dashboard.Country
{
    public class CountryService : ICountryService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHostingEnvironment _hostingEnvironment;
        private readonly IStringLocalizer _localizer;

        public CountryService(ApplicationDbContext context, IHostingEnvironment hostingEnvironment, IStringLocalizer localizer)
        {
            _context = context;
            _hostingEnvironment = hostingEnvironment;
            _localizer = localizer;
        }

        public async Task<BaseResponse<int>> CreateCountry(AddCountryViewModel model)
        {
            try
            {
                var countryEntity = new VuexyBase.Domain.Entities.Countries.Country
                {
                    NameAr = model.NameAr,
                    NameEn = model.NameEn,
                    Code = model.Code,
                    isActive = model.IsActive,
                    isDeleted = false,
                    Image = UploadHelper.Upload(model.Cover, (int)FileName.Country, _hostingEnvironment)
                };

                await _context.Countries.AddAsync(countryEntity);
                await _context.SaveChangesAsync();

                return BaseResponse<int>.Success(countryEntity.Id, _localizer["Country_Created_Successfully"].Value);
            }
            catch (Exception ex)
            {
                return BaseResponse<int>.Fail(_localizer["An_Error_Occurred_While_Creating_Country"].Value);
            }
        }

        public async Task<BaseResponse<bool>> EditCountry(EditCountryViewModel model)
        {
            try
            {
                var entity = await _context.Countries.FindAsync(model.Id);
                if (entity == null)
                {
                    return BaseResponse<bool>.Fail(_localizer["Country_Not_Found"].Value);
                }

                entity.NameAr = model.NameAr;
                entity.NameEn = model.NameEn;
                entity.Code = model.Code;
                entity.isActive = true;

                if (model.Cover != null)
                {
                    UploadHelper.DeleteFile(entity.Image, _hostingEnvironment);
                    entity.Image = UploadHelper.Upload(model.Cover, (int)FileName.Country, _hostingEnvironment);
                }

                await _context.SaveChangesAsync();

                return BaseResponse<bool>.Success(true, _localizer["Country_Updated_Successfully"].Value);
            }
            catch (Exception ex)
            {
                return BaseResponse<bool>.Fail(_localizer["An_Error_Occurred_While_Updating_Country"].Value);
            }
        }

        public async Task<BaseResponse<EditCountryViewModel>> GetCountryForEdit(int id)
        {
            try
            {
                var countryEntity = await _context.Countries.FindAsync(id);
                if (countryEntity == null)
                {
                    return BaseResponse<EditCountryViewModel>.Fail(_localizer["Country_Not_Found"].Value);
                }

                var editViewModel = new EditCountryViewModel
                {
                    Id = countryEntity.Id,
                    NameAr = countryEntity.NameAr,
                    NameEn = countryEntity.NameEn,
                    Code = countryEntity.Code,
                    IsActive = countryEntity.isActive,
                    ExistingImageUrl = AppRoutes.DashboardUrl + countryEntity.Image
                };

                return BaseResponse<EditCountryViewModel>.Success(editViewModel);
            }
            catch (Exception ex)
            {
                return BaseResponse<EditCountryViewModel>.Fail(_localizer["An_Error_Occurred_While_Retrieving_Country"].Value);
            }
        }

        public async Task<BaseResponse<bool>> DeleteCountry(int id)
        {
            try
            {
                var entity = await _context.Countries.FindAsync(id);
                if (entity == null)
                {
                    return BaseResponse<bool>.Fail(_localizer["Country_Not_Found"].Value);
                }

                entity.isDeleted = true;

                await _context.SaveChangesAsync();

                return BaseResponse<bool>.Success(true, _localizer["Country_Deleted_Successfully"].Value);
            }
            catch (Exception ex)
            {
                return BaseResponse<bool>.Fail(_localizer["An_Error_Occurred_While_Deleting_Country"].Value);
            }
        }

        public async Task<BaseResponse<bool>> ChangeState(int id)
        {
            try
            {
                var entity = await _context.Countries.FindAsync(id);
                if (entity == null)
                {
                    return BaseResponse<bool>.Fail(_localizer["Country_Not_Found"].Value);
                }

                entity.isActive = !entity.isActive;

                await _context.SaveChangesAsync();

                return BaseResponse<bool>.Success(true, _localizer["Country_State_Changed_Successfully"].Value);
            }
            catch (Exception ex)
            {
                return BaseResponse<bool>.Fail(_localizer["An_Error_Occurred_While_Changing_Country_State"].Value);
            }
        }
    }
}
