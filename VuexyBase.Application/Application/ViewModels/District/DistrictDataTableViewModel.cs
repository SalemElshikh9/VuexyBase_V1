using VuexyBase.Application.Application.Infrastructure.DataTables;

namespace VuexyBase.Application.Application.ViewModels.District
{
    public sealed class DistrictDataTableViewModel
    {
        [ColumnMap("Id")]
        public int Id { get; set; }

        [ColumnMap("NameAr", Searchable = true)]
        public string NameAr { get; set; } = string.Empty;

        [ColumnMap("NameEn", Searchable = true)]
        public string NameEn { get; set; } = string.Empty;

        [ColumnMap("City.NameAr", Searchable = true)]
        public string CityName { get; set; } = string.Empty;

        [ColumnMap("isActive")]
        public bool IsActive { get; set; }
    }
}
