using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VuexyBase.Application.Application.ViewModels.DataTables.cs;
public class DataTableResponseModel
{
        /// <summary>
        /// رقم "الرسم" (Draw) الذي أرسله الطلب، يجب إعادته كما هو.
        /// (مأخوذ من request.Draw)
        /// </summary>
        public int Draw { get; set; }

        /// <summary>
        /// إجمالي عدد السجلات في قاعدة البيانات (قبل الفلترة).
        /// (مأخوذ من totalRecords)
        /// </summary>
        public long RecordsTotal { get; set; }

        /// <summary>
        /// إجمالي عدد السجلات بعد تطبيق الفلترة (للبحث وفلتر الحالة).
        /// (مأخوذ من filteredRecords)
        /// </summary>
        public long RecordsFiltered { get; set; }

        /// <summary>
        /// البيانات الفعلية للصفحة الحالية (ستكون List<TDto>).
        /// (مأخوذ من pagedData)
        /// </summary>
        public object Data { get; set; }
    }

