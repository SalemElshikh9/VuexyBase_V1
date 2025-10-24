using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace VuexyBase.Application.Application.ViewModels.DataTables.cs
{
    /// <summary>
    /// نموذج طلب DataTable المتوافق مع jQuery DataTables Server-Side Processing
    /// </summary>
    public class DataTableRequestModel
    {
        [FromForm(Name = "draw")]
        public int Draw { get; set; }

        [FromForm(Name = "start")]
        public int Start { get; set; }

        [FromForm(Name = "length")]
        public int Length { get; set; }

        [FromForm(Name = "search[value]")]
        public string? SearchValue { get; set; }

        [FromForm(Name = "order[0][column]")]
        public int SortColumnIndex { get; set; }

        [FromForm(Name = "order[0][dir]")]
        public string? SortDirection { get; set; }

        // السماح للـ Model Binder بقراءة الـ columns تلقائياً
        public List<DataTableColumnRequest> Columns { get; set; } = new List<DataTableColumnRequest>();

        // معلومات الترتيب (Order information) - من jQuery DataTables
        public List<DataTableOrderRequest> Order { get; set; } = new List<DataTableOrderRequest>();

        // معلومات البحث (Search information) - من jQuery DataTables
        public DataTableSearchRequest Search { get; set; } = new DataTableSearchRequest();

        // الفلتر المخصص الذي يضيفه site.js
        [FromForm(Name = "status")]
        public string? Status { get; set; }

        /// <summary>
        /// الحصول على اسم العمود المراد ترتيبه بناءً على Order و Columns
        /// </summary>
        /// <returns>اسم العمود أو null إذا لم يتم تحديد ترتيب</returns>
        public string? GetSortColumnName()
        {
            if (Order == null || !Order.Any() || Columns == null)
                return null;

            var firstOrder = Order.FirstOrDefault();
            if (firstOrder == null)
                return null;

            var columnIndex = firstOrder.Column;
            if (columnIndex < 0 || columnIndex >= Columns.Count)
                return null;

            var column = Columns[columnIndex];
            return column.Data;
        }

        /// <summary>
        /// الحصول على اتجاه الترتيب بناءً على Order
        /// </summary>
        /// <returns>"asc" أو "desc"</returns>
        public string GetSortDirection()
        {
            if (Order == null || !Order.Any())
                return SortDirection ?? "asc";

            var firstOrder = Order.FirstOrDefault();
            return firstOrder?.Dir ?? SortDirection ?? "asc";
        }
    }

    /// <summary>
    /// معلومات العمود في طلب DataTable
    /// </summary>
    public class DataTableColumnRequest
    {
        /// <summary>
        /// اسم العمود (Column name)
        /// </summary>
        public string Data { get; set; } = string.Empty;

        /// <summary>
        /// اسم العمود للعرض (Column name for display)
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// هل العمود قابل للبحث (Searchable)
        /// </summary>
        public bool Searchable { get; set; }

        /// <summary>
        /// هل العمود قابل للترتيب (Orderable)
        /// </summary>
        public bool Orderable { get; set; }

        /// <summary>
        /// معلومات البحث الخاصة بالعمود
        /// </summary>
        public DataTableSearchRequest Search { get; set; } = new DataTableSearchRequest();
    }

    /// <summary>
    /// معلومات الترتيب في طلب DataTable
    /// </summary>
    public class DataTableOrderRequest
    {
        /// <summary>
        /// فهرس العمود المراد ترتيبه
        /// </summary>
        public int Column { get; set; }

        /// <summary>
        /// اتجاه الترتيب ("asc" أو "desc")
        /// </summary>
        public string Dir { get; set; } = "asc";
    }

    /// <summary>
    /// معلومات البحث في طلب DataTable
    /// </summary>
    public class DataTableSearchRequest
    {
        /// <summary>
        /// قيمة البحث
        /// </summary>
        public string Value { get; set; } = string.Empty;

        /// <summary>
        /// هل البحث باستخدام Regex
        /// </summary>
        public bool Regex { get; set; }
    }
}