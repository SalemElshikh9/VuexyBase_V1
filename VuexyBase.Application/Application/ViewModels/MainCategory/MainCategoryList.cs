using System;

namespace VuexyBase.Application.Application.ViewModels.MainCategory
{
    public class MainCategoryList
    {
        public int Id { get; set; }
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public string Image { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreationDate { get; set; }
    }
}
