using VuexyBase.Application.Application.Infrastructure.DataTables;

namespace VuexyBase.Application.Application.ViewModels.Country
{
    public sealed class CountryDataTableViewModel
    {
        [ColumnMap("Id")]
        public int Id { get; set; }

        [ColumnMap("Image", Sortable = false)]
        public string? Image { get; set; }

        [ColumnMap("NameAr", Searchable = true)]
        public string NameAr { get; set; } = string.Empty;

        [ColumnMap("NameEn", Searchable = true)]
        public string NameEn { get; set; } = string.Empty;

        [ColumnMap("Code", Searchable = true)]
        public string Code { get; set; } = string.Empty;

        [ColumnMap("isActive")]
        public bool IsActive { get; set; }
    }
}
