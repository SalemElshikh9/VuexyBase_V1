using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VuexyBase.Application.Application.ViewModels
{
    public class FilterViewModel
    {
        public int Page { get; set; } = 1;
        public string AddButtonText { get; set; }
        public string FilterActionUrl { get; set; }  // e.g., "/SubCategory/Filter"
    }
}
