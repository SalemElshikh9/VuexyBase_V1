using System;
using System.Linq;
using System.Linq.Expressions;
using VuexyBase.Domain.Entities.General;
using VuexyBase.Application.Application.Infrastructure.DataTables;
using VuexyBase.Application.Application.ViewModels;
using VuexyBase.Domain.Constants;

namespace VuexyBase.Application.Application.Infrastructure.DataTables.Specs
{
    public static class MainCategorySpec
    {
        // البناء المسبق والتخزين في الكاش
        private static readonly EntitySpec<Category, MainCategoryDataTableViewModel> _cached =
            SpecAutoBuilder.BuildFromDto<Category, MainCategoryDataTableViewModel>(
                // 1. الكويري الأساسي (لا نحتاج Includes هنا)
                baseQuery: q => q, 
                // 2. الـ Projection (كيفية تحويل Category إلى MainCategoryDto)
                projection: c => new MainCategoryDataTableViewModel {
                    Id = c.Id,
                    Image = AppRoutes.DashboardUrl + c.Image,
                    NameAr = c.NameAr,
                    NameEn = c.NameEn,
                    IsActive = c.IsActive,
                    CreationDate = c.CreationDate
                },
                // 3. الترتيب الافتراضي (مطابق لـ order: [[0, 'desc']] في site.js)
                defaultSort: c => c.Id,
                defaultAsc: false
            );

        // دالة لاستدعاء الإعدادات الجاهزة
        public static EntitySpec<Category, MainCategoryDataTableViewModel> Get() => _cached;
    }
}
