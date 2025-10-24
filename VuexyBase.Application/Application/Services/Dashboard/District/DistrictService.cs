using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.District;
using VuexyBase.Application.Application.ViewModels.District;
using VuexyBase.Application.Application.ViewModels;
using VuexyBase.Application.Persistence;
using VuexyBase.Domain.Entities.Districtes;

namespace VuexyBase.Application.Application.Services.Dashboard.District
{
    public class DistrictService : IDistrictService
    {
        private readonly ApplicationDbContext _context;
        private readonly IStringLocalizer _localizer;

        public DistrictService(ApplicationDbContext context, IStringLocalizer localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<BaseResponse<int>> CreateDistrict(AddDistrictViewModel model)
        {
            try
            {
                var districtEntity = new VuexyBase.Domain.Entities.Districtes.District
                {
                    NameAr = model.NameAr,
                    NameEn = model.NameEn,
                    CityId = model.CityId,
                    isActive = model.IsActive,
                    isDeleted = false
                };

                _context.Districts.Add(districtEntity);
                await _context.SaveChangesAsync();

                return BaseResponse<int>.Success(districtEntity.Id, _localizer["District_Created_Successfully"].Value);
            }
            catch (Exception ex)
            {
                return BaseResponse<int>.Fail(_localizer["An_Error_Occurred_While_Creating_District"].Value);
            }
        }

        public async Task<BaseResponse<bool>> EditDistrict(EditDistrictViewModel model)
        {
            try
            {
                var districtEntity = await _context.Districts.FindAsync(model.Id);
                if (districtEntity == null)
                {
                    return BaseResponse<bool>.Fail(_localizer["District_Not_Found"].Value);
                }

                districtEntity.NameAr = model.NameAr;
                districtEntity.NameEn = model.NameEn;
                districtEntity.CityId = model.CityId;
                districtEntity.isActive = model.IsActive;

                _context.Districts.Update(districtEntity);
                await _context.SaveChangesAsync();

                return BaseResponse<bool>.Success(true, _localizer["District_Updated_Successfully"].Value);
            }
            catch (Exception ex)
            {
                return BaseResponse<bool>.Fail(_localizer["An_Error_Occurred_While_Updating_District"].Value);
            }
        }

        public async Task<BaseResponse<EditDistrictViewModel>> GetDistrictForEdit(int id)
        {
            try
            {
                var districtEntity = await _context.Districts.FindAsync(id);
                if (districtEntity == null)
                {
                    return BaseResponse<EditDistrictViewModel>.Fail(_localizer["District_Not_Found"].Value);
                }

                var editViewModel = new EditDistrictViewModel
                {
                    Id = districtEntity.Id,
                    NameAr = districtEntity.NameAr,
                    NameEn = districtEntity.NameEn,
                    CityId = districtEntity.CityId,
                    IsActive = districtEntity.isActive
                };

                return BaseResponse<EditDistrictViewModel>.Success(editViewModel);
            }
            catch (Exception ex)
            {
                return BaseResponse<EditDistrictViewModel>.Fail(_localizer["Error_Fetching_District_Details"].Value);
            }
        }

        public async Task<BaseResponse<bool>> DeleteDistrict(int id)
        {
            try
            {
                var districtEntity = await _context.Districts.FindAsync(id);
                if (districtEntity == null)
                {
                    return BaseResponse<bool>.Fail(_localizer["District_Not_Found"].Value);
                }

                districtEntity.isDeleted = true;

                _context.Districts.Update(districtEntity);
                await _context.SaveChangesAsync();

                return BaseResponse<bool>.Success(true, _localizer["District_Deleted_Successfully"].Value);
            }
            catch (Exception ex)
            {
                return BaseResponse<bool>.Fail(_localizer["Error_Deleting_District"].Value);
            }
        }

        public async Task<BaseResponse<bool>> ChangeState(int id)
        {
            try
            {
                var districtEntity = await _context.Districts.FindAsync(id);
                if (districtEntity == null)
                {
                    return BaseResponse<bool>.Fail(_localizer["District_Not_Found"].Value);
                }

                districtEntity.isActive = !districtEntity.isActive;

                _context.Districts.Update(districtEntity);
                await _context.SaveChangesAsync();

                return BaseResponse<bool>.Success(true, _localizer["Status_Changed_Successfully"].Value);
            }
            catch (Exception ex)
            {
                return BaseResponse<bool>.Fail(_localizer["Error_Changing_District_Status"].Value);
            }
        }

        public async Task<List<SelectListItem>> GetCitiesDropdown()
        {
            var cities = await _context.Cities
                .Where(c => !c.IsDeleted && c.IsActive)
                .Select(c => new SelectListItem 
                { 
                    Value = c.Id.ToString(), 
                    Text = c.NameAr 
                })
                .ToListAsync();

            return cities;
        }
    }
}
