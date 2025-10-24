using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.City;
using VuexyBase.Application.Application.ViewModels.City;
using VuexyBase.Application.Application.ViewModels;
using VuexyBase.Application.Persistence;
using VuexyBase.Domain.Entities.Cities;

namespace VuexyBase.Application.Application.Services.Dashboard.City
{
    public class CityService : ICityService
    {
        private readonly ApplicationDbContext _context;
        private readonly IStringLocalizer _localizer;

        public CityService(ApplicationDbContext context, IStringLocalizer localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<BaseResponse<int>> CreateCity(AddCityViewModel model)
        {
            try
            {
                var cityEntity = new VuexyBase.Domain.Entities.Cities.City
                {
                    NameAr = model.NameAr,
                    NameEn = model.NameEn,
                    IsActive = model.IsActive,
                    CountryId = model.CountryId,
                    CreationDate = DateTime.Now,
                    IsDeleted = false
                };

                _context.Cities.Add(cityEntity);
                await _context.SaveChangesAsync();

                return BaseResponse<int>.Success(cityEntity.Id, _localizer["City_Created_Successfully"].Value);
            }
            catch (Exception ex)
            {
                return BaseResponse<int>.Fail(_localizer["An_Error_Occurred_While_Creating_City"].Value);
            }
        }

        public async Task<BaseResponse<bool>> EditCity(EditCityViewModel model)
        {
            try
            {
                var cityEntity = await _context.Cities.FindAsync(model.Id);
                if (cityEntity == null)
                {
                    return BaseResponse<bool>.Fail(_localizer["City_Not_Found"].Value);
                }

                cityEntity.NameAr = model.NameAr;
                cityEntity.NameEn = model.NameEn;
                cityEntity.IsActive = model.IsActive;
                cityEntity.CountryId = model.CountryId;
                cityEntity.UpdateDate = DateTime.Now;

                _context.Cities.Update(cityEntity);
                await _context.SaveChangesAsync();

                return BaseResponse<bool>.Success(true, _localizer["City_Updated_Successfully"].Value);
            }
            catch (Exception ex)
            {
                return BaseResponse<bool>.Fail(_localizer["An_Error_Occurred_While_Updating_City"].Value);
            }
        }

        public async Task<BaseResponse<EditCityViewModel>> GetCityForEdit(int id)
        {
            try
            {
                var cityEntity = await _context.Cities.FindAsync(id);
                if (cityEntity == null)
                {
                    return BaseResponse<EditCityViewModel>.Fail(_localizer["City_Not_Found"].Value);
                }

                var editViewModel = new EditCityViewModel
                {
                    Id = cityEntity.Id,
                    NameAr = cityEntity.NameAr,
                    NameEn = cityEntity.NameEn,
                    IsActive = cityEntity.IsActive,
                    CountryId = cityEntity.CountryId
                };

                return BaseResponse<EditCityViewModel>.Success(editViewModel);
            }
            catch (Exception ex)
            {
                return BaseResponse<EditCityViewModel>.Fail(_localizer["Error_Fetching_City_Details"].Value);
            }
        }

        public async Task<BaseResponse<bool>> DeleteCity(int id)
        {
            try
            {
                var cityEntity = await _context.Cities.FindAsync(id);
                if (cityEntity == null)
                {
                    return BaseResponse<bool>.Fail(_localizer["City_Not_Found"].Value);
                }

                cityEntity.IsDeleted = true;
                cityEntity.UpdateDate = DateTime.UtcNow;

                _context.Cities.Update(cityEntity);
                await _context.SaveChangesAsync();

                return BaseResponse<bool>.Success(true, _localizer["City_Deleted_Successfully"].Value);
            }
            catch (Exception ex)
            {
                return BaseResponse<bool>.Fail(_localizer["Error_Deleting_City"].Value);
            }
        }

        public async Task<BaseResponse<bool>> ChangeState(int id)
        {
            try
            {
                var cityEntity = await _context.Cities.FindAsync(id);
                if (cityEntity == null)
                {
                    return BaseResponse<bool>.Fail(_localizer["City_Not_Found"].Value);
                }

                cityEntity.IsActive = !cityEntity.IsActive;
                cityEntity.UpdateDate = DateTime.UtcNow;

                _context.Cities.Update(cityEntity);
                await _context.SaveChangesAsync();

                return BaseResponse<bool>.Success(true, _localizer["Status_Changed_Successfully"].Value);
            }
            catch (Exception ex)
            {
                return BaseResponse<bool>.Fail(_localizer["Error_Changing_City_Status"].Value);
            }
        }

        public async Task<List<SelectListItem>> GetCountriesDropdown()
        {
            try
            {
                var countries = await _context.Countries
                    .Where(c => !c.isDeleted && c.isActive)
                    .Select(c => new SelectListItem
                    {
                        Value = c.Id.ToString(),
                        Text = c.NameAr
                    })
                    .ToListAsync();

                return countries;
            }
            catch (Exception)
            {
                return new List<SelectListItem>();
            }
        }
    }
}