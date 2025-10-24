using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VuexyBase.Application.Application.ViewModels.Sliders
{
    public class SlidersViewModel
    {
        public int Id { get; set; }

        public string Image { get; set; }

        public DateTime CreationDate { get; set; } 

        public DateTime ExpirationDate { get; set; }

        public bool IsActive { get; set; }
    }
}
