using System;

namespace VuexyBase.Application.Application.ViewModels.SubCategory
{
    public class SubCategoryViewModel
    {
        public int Id { get; set; }
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } // للعرض
        public bool IsActive { get; set; }
        public DateTime CreationDate { get; set; }
        public DateTime? UpdateDate { get; set; }
    }
}
