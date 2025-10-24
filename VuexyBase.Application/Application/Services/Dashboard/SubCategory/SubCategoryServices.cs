using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System.Globalization;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.SubCategory;
using VuexyBase.Application.Application.ViewModels.SubCategory;
using VuexyBase.Application.Application.ViewModels;
using VuexyBase.Application.Application.Common.Results;
using VuexyBase.Application.Persistence;
using VuexyBase.Domain.Entities.General;

namespace VuexyBase.Application.Application.Services.Dashboard.SubCategory
{
    public class SubCategoryServices : ISubCategoryService
    {
        private readonly ApplicationDbContext _context;
        private readonly IStringLocalizer _localizer;

        public SubCategoryServices(ApplicationDbContext context, IStringLocalizer localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<BaseResponse<int>> CreateSubCategory(AddSubCategoryViewModel model)
        {
            try
            {
                var subCategoryEntity = new VuexyBase.Domain.Entities.General.SubCategory
                {
                    NameAr = model.NameAr,
                    NameEn = model.NameEn,
                    CategoryId = model.CategoryId,
                    CreationDate = DateTime.Now,
                    UpdateDate = DateTime.Now,
                    IsActive = model.IsActive
                };

                await _context.SubCategories.AddAsync(subCategoryEntity);
                await _context.SaveChangesAsync();

                return BaseResponse<int>.Success(subCategoryEntity.Id, _localizer["SubCategory_Created_Successfully"].Value);
            }
            catch (Exception ex)
            {
                // Log the exception ex
                return BaseResponse<int>.Fail(_localizer["An_Error_Occurred_While_Creating_Category"].Value);
            }
        }

        public async Task<BaseResponse<bool>> EditSubCategory(EditSubCategoryViewModel model)
        {
            try
            {
                var subCategory = await _context.SubCategories.FindAsync(model.Id);
                if (subCategory == null || subCategory.IsDeleted)
                {
                    return BaseResponse<bool>.Fail(_localizer["SubCategory_Not_Found"].Value);
                }

                subCategory.NameAr = model.NameAr;
                subCategory.NameEn = model.NameEn;
                subCategory.CategoryId = model.CategoryId;
                subCategory.UpdateDate = DateTime.Now;

                _context.SubCategories.Update(subCategory);
                await _context.SaveChangesAsync();

                return BaseResponse<bool>.Success(true, _localizer["SubCategory_Updated_Successfully"].Value);
            }
            catch
            {
                // Log the exception ex
                return BaseResponse<bool>.Fail(_localizer["An_Error_Occurred_While_Updating_Category"].Value);
            }
        }

        public async Task<BaseResponse<bool>> DeleteSubCategory(int id)
        {
            try
            {
                var subCategory = await _context.SubCategories.FindAsync(id);
                if (subCategory == null) return BaseResponse<bool>.Fail(_localizer["SubCategory_Not_Found"].Value);

                subCategory.IsDeleted = true;
                _context.Update(subCategory);
                await _context.SaveChangesAsync();
                return BaseResponse<bool>.Success(true, _localizer["SubCategory_Deleted_Successfully"].Value);
            }
            catch (Exception) { return BaseResponse<bool>.Fail(_localizer["Error_Deleting_Category"].Value); }
        }

        public async Task<BaseResponse<bool>> ChangeStatus(int id)
        {
            try
            {
                var subCategory = await _context.SubCategories.FindAsync(id);
                if (subCategory == null) return BaseResponse<bool>.Fail(_localizer["SubCategory_Not_Found"].Value);

                subCategory.IsActive = !subCategory.IsActive;
                _context.Update(subCategory);
                await _context.SaveChangesAsync();
                return BaseResponse<bool>.Success(subCategory.IsActive, _localizer["Status_Changed_Successfully"].Value);
            }
            catch (Exception) { return BaseResponse<bool>.Fail(_localizer["Error_Changing_Status"].Value); }
        }

        public async Task<BaseResponse<EditSubCategoryViewModel>> GetSubCategoryForEdit(int id)
        {
            try
            {
                var subCategory = await _context.SubCategories
                    .Where(sc => sc.Id == id && !sc.IsDeleted)
                    .Select(sc => new EditSubCategoryViewModel
                    {
                        Id = sc.Id,
                        NameAr = sc.NameAr,
                        NameEn = sc.NameEn,
                        CategoryId = sc.CategoryId
                    })
                    .FirstOrDefaultAsync();

                if (subCategory == null)
                {
                    return BaseResponse<EditSubCategoryViewModel>.Fail(_localizer["SubCategory_Not_Found"].Value);
                }

                return BaseResponse<EditSubCategoryViewModel>.Success(subCategory);
            }
            catch (Exception)
            {
                return BaseResponse<EditSubCategoryViewModel>.Fail(_localizer["Error_Fetching_Category_Details"].Value);
            }
        }

        public async Task<List<SelectListItem>> GetMainCategoriesForDropdown()
        {
            return await _context.Categories
                .Where(c => !c.IsDeleted && c.IsActive)
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = CultureInfo.CurrentCulture.Name == "ar" ? c.NameAr : c.NameEn
                })
                .ToListAsync();
        }

    }
}