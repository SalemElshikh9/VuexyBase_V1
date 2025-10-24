using Microsoft.AspNetCore.Mvc;
using VuexyBase.Application.Application.Infrastructure.DataTables;
using VuexyBase.Application.Application.Infrastructure.DataTables.Specs;
using VuexyBase.Application.Application.ViewModels.DataTables.cs;
using VuexyBase.Application.Persistence;
using VuexyBase.Domain.Entities.General;

namespace VuexyBase.Dashboard.Controllers
{
    public class DataTableController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DataTableController(ApplicationDbContext context)
        {
            _context = context;
        }

        // الـ Enum لتأمين نقطة الدخول
        public enum AllowedEntities { MainCategory, SubCategory, City, District, Country }

        [HttpPost]
        public async Task<IActionResult> GetData(
            [FromQuery] string entityName, // ?entityName=MainCategory
            [FromForm] DataTableRequestModel request, // بيانات الـ DataTable
            CancellationToken ct)
        {
            if (!Enum.TryParse(entityName, true, out AllowedEntities entity))
                return BadRequest("Unknown entity.");

            try
            {
                // بناءً على الـ Enum، اختر الـ Spec ونفذ المحرك
                switch (entity)
                {
                    case AllowedEntities.MainCategory:
                        return Ok(await DataTableEngine.HandleAsync(
                            _context.Categories, MainCategorySpec.Get(), request, ct));

                    case AllowedEntities.SubCategory:
                        return Ok(await DataTableEngine.HandleAsync(
                            _context.SubCategories, SubCategorySpec.Get(), request, ct));

                    case AllowedEntities.City:
                        return Ok(await DataTableEngine.HandleAsync(
                            _context.Cities, CitySpec.Get(), request, ct));

                    case AllowedEntities.District:
                        return Ok(await DataTableEngine.HandleAsync(
                            _context.Districts, DistrictSpec.Get(), request, ct));
                    
                    case AllowedEntities.Country:
                        return Ok(await DataTableEngine.HandleAsync(
                            _context.Countries, CountrySpec.Get(), request, ct));
                    
                    default:
                        return BadRequest("Entity not configured.");
                }
            }
            catch (Exception ex)
            {
                // الأفضل تسجيل الخطأ هنا
                return StatusCode(500, ex.Message); // (للتصحيح المؤقت)
            }
        }
    }
}
