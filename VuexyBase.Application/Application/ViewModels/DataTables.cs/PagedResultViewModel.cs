using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VuexyBase.Application.Application.ViewModels.DataTables.cs;
// ViewModel لإرجاع البيانات
public class PagedResultViewModel<T>
{
    public IEnumerable<T> Items { get; set; }
    public int TotalRecords { get; set; }
    public int FilteredRecords { get; set; }
}
