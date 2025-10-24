using System;
using System.Linq;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using VuexyBase.Domain.Entities.General;
using VuexyBase.Application.Application.Infrastructure.DataTables;
using VuexyBase.Application.Application.ViewModels.SubCategory;

namespace VuexyBase.Application.Application.Infrastructure.DataTables.Specs
{
    public static class SubCategorySpec
    {
        private static readonly EntitySpec<SubCategory, SubCategoryDataTableViewModel> _cached =
            SpecAutoBuilder.BuildFromDto<SubCategory, SubCategoryDataTableViewModel>(
                // 1. ✨ الكويري الأساسي (فلتر العناصر المحذوفة + Include)
                baseQuery: q => q.Where(sc => !sc.IsDeleted).Include(sc => sc.Category),
                // 2. الـ Projection (مع ملء العمود الوهمي)
                projection: sc => new SubCategoryDataTableViewModel {
                    Id = sc.Id,
                    NameAr = sc.NameAr,
                    NameEn = sc.NameEn,
                    IsActive = sc.IsActive,
                    CreationDate = sc.CreationDate,
                    // (يمكنك إضافة لوجيك لغة هنا لو أردت)
                    CategoryName = sc.Category.NameAr 
                },
                // 3. الترتيب الافتراضي
                defaultSort: sc => sc.Id,
                defaultAsc: false
            );

        public static EntitySpec<SubCategory, SubCategoryDataTableViewModel> Get() => _cached;
    }
}
