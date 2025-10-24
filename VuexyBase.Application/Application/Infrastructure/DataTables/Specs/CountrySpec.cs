using System;
using System.Linq;
using System.Linq.Expressions;
using VuexyBase.Domain.Entities.Countries;
using VuexyBase.Application.Application.Infrastructure.DataTables;
using VuexyBase.Application.Application.ViewModels.Country;
using VuexyBase.Domain.Constants;

namespace VuexyBase.Application.Application.Infrastructure.DataTables.Specs
{
    public static class CountrySpec
    {
        // البناء المسبق والتخزين في الكاش
        private static readonly EntitySpec<Country, CountryDataTableViewModel> _cached =
            SpecAutoBuilder.BuildFromDto<Country, CountryDataTableViewModel>(
                // 1. الكويري الأساسي (فلتر العناصر المحذوفة)
                baseQuery: q => q.Where(c => !c.isDeleted),
                // 2. الـ Projection (كيفية تحويل Country إلى CountryDataTableViewModel)
                projection: c => new CountryDataTableViewModel {
                    Id = c.Id,
                    Image = AppRoutes.DashboardUrl + c.Image,
                    NameAr = c.NameAr,
                    NameEn = c.NameEn,
                    Code = c.Code,
                    IsActive = c.isActive
                },
                // 3. الترتيب الافتراضي (مطابق لـ order: [[0, 'desc']] في site.js)
                defaultSort: c => c.Id,
                defaultAsc: false
            );

        // دالة لاستدعاء الإعدادات الجاهزة
        public static EntitySpec<Country, CountryDataTableViewModel> Get() => _cached;
    }
}
