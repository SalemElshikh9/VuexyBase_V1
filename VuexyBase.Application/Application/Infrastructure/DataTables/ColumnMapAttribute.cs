using System.ComponentModel.DataAnnotations;

namespace VuexyBase.Application.Application.Infrastructure.DataTables
{
    /// <summary>
    /// Attribute لتحديد مسار الخاصية داخل الكيان
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class ColumnMapAttribute : Attribute
    {
        public string EntityPath { get; }
        public bool Sortable { get; init; } = true;
        public bool Searchable { get; init; } = false;
        
        /// <summary>
        /// يحدد مسار الخاصية داخل الكيان.
        /// مثال: "Id", "NameAr", أو "Category.NameAr" (للأعمدة الوهمية)
        /// </summary>
        public ColumnMapAttribute(string entityPath) => EntityPath = entityPath;
    }
}
