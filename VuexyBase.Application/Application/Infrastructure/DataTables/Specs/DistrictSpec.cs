using System;
using System.Linq;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using VuexyBase.Domain.Entities.Districtes;
using VuexyBase.Application.Application.Infrastructure.DataTables;
using VuexyBase.Application.Application.ViewModels.District;

namespace VuexyBase.Application.Application.Infrastructure.DataTables.Specs
{
    public static class DistrictSpec
    {
        // البناء المسبق والتخزين في الكاش
        private static readonly EntitySpec<District, DistrictDataTableViewModel> _cached =
            SpecAutoBuilder.BuildFromDto<District, DistrictDataTableViewModel>(
                // 1. الكويري الأساسي (فلتر العناصر المحذوفة + Include)
                baseQuery: q => q.Where(d => !d.isDeleted).Include(d => d.City),
                // 2. الـ Projection (كيفية تحويل District إلى DistrictDataTableViewModel)
                projection: d => new DistrictDataTableViewModel
                {
                    Id = d.Id,
                    NameAr = d.NameAr,
                    NameEn = d.NameEn,
                    IsActive = d.isActive,
                    CityName = d.City != null ? d.City.NameAr : ""
                },
                // 3. الترتيب الافتراضي (مطابق لـ order: [[0, 'desc']] في site.js)
                defaultSort: d => d.Id,
                defaultAsc: false
            );

        // دالة لاستدعاء الإعدادات الجاهزة
        public static EntitySpec<District, DistrictDataTableViewModel> Get() => _cached;
    }
}
