using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using VuexyBase.Application.Application.Common.Helpers;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.MainCategories;
using VuexyBase.Application.Application.ViewModels;
using VuexyBase.Application.Application.ViewModels.Category;
using VuexyBase.Application.Application.ViewModels.MainCategory;
using VuexyBase.Application.Persistence;
using VuexyBase.Domain.Enums.Helper;
using VuexyBase.Domain.Constants;


namespace VuexyBase.Application.Application.Services.Dashboard.MainCategory
{
    // الواجهة الكاملة التي تصف كل وظائف الخدمة

    public class MainCategoryServices : IMainCategoryService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHostingEnvironment _hostingEnvironment;
        private readonly IStringLocalizer _localizer;

        public MainCategoryServices(ApplicationDbContext context, IHostingEnvironment hostingEnvironment, IStringLocalizer localizer)
        {
            _context = context;
            _hostingEnvironment = hostingEnvironment;
            _localizer = localizer;
        }

        public async Task<BaseResponse<int>> CreateCategory(AddCategoryViewModel model)
        {
            try
            {
                var categoryEntity = new VuexyBase.Domain.Entities.General.Category
                {
                    NameAr = model.NameAr,
                    NameEn = model.NameEn,
                    CreationDate = DateTime.UtcNow,
                    UpdateDate = DateTime.UtcNow,
                    IsActive = model.IsActive,
                    Image = UploadHelper.Upload(model.Cover, (int)FileName.Category, _hostingEnvironment)
                };

                await _context.Categories.AddAsync(categoryEntity);
                await _context.SaveChangesAsync();

                return BaseResponse<int>.Success(categoryEntity.Id, _localizer["Category_Created_Successfully"].Value);
            }
            catch (Exception ex)
            {
                // Log the exception ex
                return BaseResponse<int>.Fail(_localizer["An_Error_Occurred_While_Creating_Category"].Value);
            }
        }

        public async Task<BaseResponse<bool>> EditCategory(EditCategoryViewModel model)
        {
            try
            {
                var category = await _context.Categories.FindAsync(model.Id);
                if (category == null || category.IsDeleted)
                {
                    return BaseResponse<bool>.Fail(_localizer["Category_Not_Found"].Value);
                }

                category.NameAr = model.NameAr;
                category.NameEn = model.NameEn;
                category.UpdateDate = DateTime.UtcNow;

                if (model.Cover != null)
                {
                    UploadHelper.DeleteFile(category.Image, _hostingEnvironment);
                    category.Image = UploadHelper.Upload(model.Cover, (int)FileName.Category, _hostingEnvironment);
                }

                _context.Categories.Update(category);
                await _context.SaveChangesAsync();

                return BaseResponse<bool>.Success(true, _localizer["Category_Updated_Successfully"].Value);
            }
            catch
            {
                // Log the exception ex
                return BaseResponse<bool>.Fail(_localizer["An_Error_Occurred_While_Updating_Category"].Value);
            }
        }

        public async Task<BaseResponse<bool>> DeleteCategory(int id)
        {
            try
            {
                var category = await _context.Categories.FindAsync(id);
                if (category == null) return BaseResponse<bool>.Fail(_localizer["Category_Not_Found"].Value);

                category.IsDeleted = true;
                _context.Update(category);
                await _context.SaveChangesAsync();
                return BaseResponse<bool>.Success(true, _localizer["Category_Deleted_Successfully"].Value);
            }
            catch (Exception) { return BaseResponse<bool>.Fail(_localizer["Error_Deleting_Category"].Value); }
        }

        public async Task<BaseResponse<bool>> ChangeStatus(int id)
        {
            try
            {
                var category = await _context.Categories.FindAsync(id);
                if (category == null) return BaseResponse<bool>.Fail(_localizer["Category_Not_Found"].Value);

                category.IsActive = !category.IsActive;
                _context.Update(category);
                await _context.SaveChangesAsync();
                return BaseResponse<bool>.Success(category.IsActive, _localizer["Status_Changed_Successfully"].Value);
            }
            catch (Exception) { return BaseResponse<bool>.Fail(_localizer["Error_Changing_Status"].Value); }
        }


        public async Task<BaseResponse<EditCategoryViewModel>> GetCategoryForEdit(int id)
        {
            try
            {
                var category = await _context.Categories
                    .Where(c => c.Id == id && !c.IsDeleted)
                    .Select(c => new EditCategoryViewModel
                    {
                        Id = c.Id,
                        NameAr = c.NameAr,
                        NameEn = c.NameEn,
                        // ✨ الخطوة 2: قم بتمرير مسار الصورة من قاعدة البيانات إلى الحقل الجديد
                        ExistingImageUrl = AppRoutes.DashboardUrl + c.Image
                    })
                    .FirstOrDefaultAsync();

                if (category == null)
                {
                    return BaseResponse<EditCategoryViewModel>.Fail(_localizer["Category_Not_Found"].Value);
                }

                return BaseResponse<EditCategoryViewModel>.Success(category);
            }
            catch (Exception)
            {
                return BaseResponse<EditCategoryViewModel>.Fail(_localizer["Error_Fetching_Category_Details"].Value);
            }
        }

    }
}

