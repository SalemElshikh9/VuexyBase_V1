using System;

namespace VuexyBase.Application.Application.ViewModels.SubCategory
{
    public class SubCategoryList
    {
        public int Id { get; set; }
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public string CategoryName { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreationDate { get; set; }
    }
}
