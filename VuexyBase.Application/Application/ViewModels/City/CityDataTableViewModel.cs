using VuexyBase.Application.Application.Infrastructure.DataTables;

namespace VuexyBase.Application.Application.ViewModels.City
{
    public sealed class CityDataTableViewModel
    {
        // (site.js) يستخدم 'id' للأزرار
        [ColumnMap("Id", Sortable = true)]           
        public int Id { get; init; }

        [ColumnMap("NameAr", Sortable = true, Searchable = true)] 
        public string? NameAr { get; init; }

        [ColumnMap("NameEn", Sortable = true, Searchable = true)] 
        public string? NameEn { get; init; }

        // (site.js) يستخدم 'isActive' للحالة
        [ColumnMap("IsActive", Sortable = true)]           
        public bool IsActive { get; init; }
        
        [ColumnMap("CreationDate", Sortable = true)]
        public DateTime CreationDate { get; init; }
    }
}
