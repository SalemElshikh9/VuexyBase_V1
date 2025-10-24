using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VuexyBase.Application.Application.Common.Results;
using VuexyBase.Application.Application.ViewModels.Category;

namespace VuexyBase.Application.Application.Contracts.Application.Dashboard.Category
{
    public interface ICategoryService
    {
        Task<ListResultViewModel<CategorisList>> GetAllCategories();
        Task<ListResultViewModel<int>> GetCategoriesStatusNumber();

        Task<bool> EditCategory(UpdateCategoryViewModel categoryVM); 
        Task<bool> CreateCategory(AddCategoryViewModel category);
        Task<bool> DeleteCategory(int id);

        Task<bool> ChangeStatus(int id);
        Task<ListResultViewModel<CategorisList>> FilterCategories(int length, string search, string status);
        Task<(IEnumerable<CategorisList> Items, int Total, int Filtered)> GetCategoriesPagedAsync(int start, int length, string? search, string? status, string? orderColumn, string? orderDirection);
    }
}
