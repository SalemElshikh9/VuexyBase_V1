using System;
using System.Linq;
using System.Linq.Expressions;
using VuexyBase.Domain.Entities.Cities;
using VuexyBase.Application.Application.Infrastructure.DataTables;
using VuexyBase.Application.Application.ViewModels.City;

namespace VuexyBase.Application.Application.Infrastructure.DataTables.Specs
{
    public static class CitySpec
    {
        // البناء المسبق والتخزين في الكاش
        private static readonly EntitySpec<City, CityDataTableViewModel> _cached =
            SpecAutoBuilder.BuildFromDto<City, CityDataTableViewModel>(
                // 1. الكويري الأساسي (لا نحتاج Includes هنا)
                baseQuery: q => q.Where(c => !c.IsDeleted), 
                // 2. الـ Projection (كيفية تحويل City إلى CityDataTableViewModel)
                projection: c => new CityDataTableViewModel {
                    Id = c.Id,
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
        public static EntitySpec<City, CityDataTableViewModel> Get() => _cached;
    }
}
