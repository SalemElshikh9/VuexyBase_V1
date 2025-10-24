using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VuexyBase.Application.Application.Common.Helpers;
using VuexyBase.Application.Application.Common.Results;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.Category;
using VuexyBase.Application.Application.ViewModels.Category;
using VuexyBase.Application.Application.ViewModels.TrainingPackages;
using VuexyBase.Application.Persistence;
using VuexyBase.Domain.Enums.Helper;

namespace VuexyBase.Application.Application.Services.Dashboard.Category
{
    public class CategoryService : ICategoryService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHostingEnvironment _hostingEnvironment;

        public CategoryService(ApplicationDbContext context, IHostingEnvironment hostingEnvironment)
        {
            _context = context;
            _hostingEnvironment = hostingEnvironment;
        }

        public async Task<ListResultViewModel<CategorisList>> FilterCategories(int length = 0, string search = "", string status = "")
        {
            var query = _context.Categories
                .Where(c => !c.IsDeleted);

            // Stats (before filtering by search or status)
            var activeNumber = await query.CountAsync(c => c.IsActive);
            var disabledNumber = await query.CountAsync(c => !c.IsActive);
            var totalNumber = await query.CountAsync();

            // Await stat counts in parallel
            //await Task.WhenAll(activeNumberTask, disabledNumberTask, totalNumberTask);

            // Apply search filter
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(c => c.NameAr.Contains(search) || c.NameEn.Contains(search));
            }

            // Apply status filter
            if (!string.IsNullOrWhiteSpace(status) && bool.TryParse(status, out bool isActiveStatus))
            {
                query = query.Where(c => c.IsActive == isActiveStatus);
            }

            // Take only needed items
            var filteredCategories = await query
                .OrderByDescending(c => c.CreationDate)
                .Take(length)
                .Select(c => new CategorisList
                {
                    Id = c.Id,
                    NameAr = c.NameAr,
                    NameEn = c.NameEn,
                    Image = c.Image,
                    IsActive = c.IsActive,
                    CreationDate = c.CreationDate,
                    UpdateDate = c.UpdateDate
                })
                .ToListAsync();


            return new ListResultViewModel<CategorisList>
            {
                ActiveCount = activeNumber,
                InactiveCount = disabledNumber,
                TotalCount = totalNumber,
                Items = filteredCategories
            };
        }

       
        public async Task<bool> EditCategory(UpdateCategoryViewModel categoryVM)
        {
            const int foldernumber = (int)FileName.Category;

            var category = await _context.Categories.FindAsync(categoryVM.Id);
            if (category is null)
                return false;

            var hasNewCover = categoryVM.Cover is not null;

            var oldcover = category.Image;

            category.NameAr = categoryVM.NameAr;
            category.NameEn = categoryVM.NameEn;
            category.UpdateDate = DateTime.UtcNow;
            

            if (hasNewCover)
            {
                category.Image = UploadHelper.Upload(categoryVM.Cover, foldernumber, _hostingEnvironment);
                UploadHelper.DeleteFile(oldcover, _hostingEnvironment);
            }

            try
            {
                _context.Categories.Update(category);
                await _context.SaveChangesAsync();
                return true;

            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> CreateCategory(AddCategoryViewModel category)
        {
            const int foldernumber = (int)FileName.Category;
            var categoryEntity = new VuexyBase.Domain.Entities.General.Category
            {
                NameAr = category.NameAr,
                NameEn = category.NameEn,
                CreationDate = DateTime.UtcNow,
                UpdateDate = DateTime.UtcNow,
                IsActive = true,
                IsDeleted = false,


                Image = UploadHelper.Upload(category.Cover, foldernumber, _hostingEnvironment)
            };
            try
            {
                _context.Categories.Add(categoryEntity);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }

        }

        public async Task<bool> DeleteCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category is null)
            {
                return false;
            }

            category.IsDeleted = true;

            try
            {
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;

            }




        }
        [HttpPost]
        public async Task<bool> ChangeStatus(int id)
        {
            VuexyBase.Domain.Entities.General.Category categoryStat = await _context.Categories.FindAsync(id);

            if (categoryStat is null)
            {
                return false;
            }

            categoryStat.IsActive = !categoryStat.IsActive;
            try
            {
                _context.Categories.Update(categoryStat);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<ListResultViewModel<CategorisList>> GetAllCategories()
        {
            var Category = await _context.Categories
              .Where(m => !m.IsDeleted)
              .Select(mg => new CategorisList
              {
                  Id = mg.Id,
                  NameAr = mg.NameAr,
                  NameEn = mg.NameEn,
                  Image = mg.Image,
                  IsActive = mg.IsActive,
                  CreationDate = mg.CreationDate
              })
              .ToListAsync();

            var total = Category.Count();
            var active = Category.Count(x => x.IsActive);
            var inactive = total - active;



            return new ListResultViewModel<CategorisList>
            {
                Items = Category,
                TotalCount = total,
                ActiveCount = active,
                InactiveCount = inactive
            };
        }
        public async Task<ListResultViewModel<int>> GetCategoriesStatusNumber()
        {
            var Category =  _context.Categories
              .Where(m => !m.IsDeleted);
              

            var total = await Category.CountAsync();
            var active = await Category.CountAsync(x => x.IsActive);
            var inactive = total - active;



            return new ListResultViewModel<int>
            {
                Items = new List<int>(),
                TotalCount = total,
                ActiveCount = active,
                InactiveCount = inactive
            };
        }

        public async Task<(IEnumerable<CategorisList> Items, int Total, int Filtered)> GetCategoriesPagedAsync(
            int start,
            int length,
            string? search,
            string? status,
            string? orderColumn,
            string? orderDirection)
        {
            var baseQuery = _context.Categories
                .Where(c => !c.IsDeleted);

            var totalCount = await baseQuery.CountAsync();

            if (!string.IsNullOrWhiteSpace(search))
            {
                baseQuery = baseQuery.Where(c => c.NameAr.Contains(search) || c.NameEn.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(status) && bool.TryParse(status, out var isActive))
            {
                baseQuery = baseQuery.Where(c => c.IsActive == isActive);
            }

            var filteredCount = await baseQuery.CountAsync();

            // Sorting
            IOrderedQueryable<VuexyBase.Domain.Entities.General.Category>? ordered;
            var direction = (orderDirection ?? "desc").ToLowerInvariant();
            switch ((orderColumn ?? "CreationDate").ToLowerInvariant())
            {
                case "namear":
                    ordered = direction == "asc" ? baseQuery.OrderBy(c => c.NameAr) : baseQuery.OrderByDescending(c => c.NameAr);
                    break;
                case "nameen":
                    ordered = direction == "asc" ? baseQuery.OrderBy(c => c.NameEn) : baseQuery.OrderByDescending(c => c.NameEn);
                    break;
                case "isactive":
                    ordered = direction == "asc" ? baseQuery.OrderBy(c => c.IsActive) : baseQuery.OrderByDescending(c => c.IsActive);
                    break;
                case "creationdate":
                default:
                    ordered = direction == "asc" ? baseQuery.OrderBy(c => c.CreationDate) : baseQuery.OrderByDescending(c => c.CreationDate);
                    break;
            }

            var items = await ordered
                .Skip(start)
                .Take(length)
                .Select(c => new CategorisList
                {
                    Id = c.Id,
                    NameAr = c.NameAr,
                    NameEn = c.NameEn,
                    Image = c.Image,
                    IsActive = c.IsActive,
                    CreationDate = c.CreationDate,
                    UpdateDate = c.UpdateDate
                })
                .ToListAsync();

            return (items, totalCount, filteredCount);
        }

      



    }
}
