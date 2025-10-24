using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VuexyBase.Application.Application.ViewModels.City
{
    public class CitiesList
    {
        public int Id { get; set; }
        public int CountryId { get; set; }
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public string CountryName { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreationDate { get; set; }
        public DateTime? UpdateDate { get; set; }
    }
}
