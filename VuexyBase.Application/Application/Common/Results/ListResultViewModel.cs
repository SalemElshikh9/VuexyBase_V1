using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VuexyBase.Application.Common.Results;

namespace VuexyBase.Application.Application.Common.Results
{
    public class ListResultViewModel<T>
    {
        public PagingDetails Pagination { get; set; }

        public int TotalCount { get; set; }
        public int ActiveCount { get; set; }
        public int InactiveCount { get; set; }
        public List<T> Items { get; set; } = new List<T>();
        //public List<string> Modules { get; set; }

    }
}
