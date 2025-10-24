using System.Reflection;
using System.Linq.Expressions;

namespace VuexyBase.Application.Application.Infrastructure.DataTables
{
    /// <summary>
    /// البنّاء الآلي الذكي الذي يحول الـ Attributes إلى Expressions آمنة
    /// </summary>
    public static class SpecAutoBuilder
    {
        public static EntitySpec<TEntity, TDto> BuildFromDto<TEntity, TDto>(
            Func<IQueryable<TEntity>, IQueryable<TEntity>> baseQuery,
            Expression<Func<TEntity, TDto>> projection,
            Expression<Func<TEntity, object?>> defaultSort,
            bool defaultAsc = true)
            where TEntity : class
        {
            var cols = new Dictionary<string, ColumnSpec<TEntity>>(StringComparer.OrdinalIgnoreCase);

            foreach (var prop in typeof(TDto).GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                var map = prop.GetCustomAttribute<ColumnMapAttribute>();
                if (map is null) continue;

                var sortKey = map.Sortable ? BuildObjectSelector<TEntity>(map.EntityPath)
                                           : (Expression<Func<TEntity, object?>>)(e => null);
                var searchKeys = map.Searchable
                    ? new[] { BuildStringSelector<TEntity>(map.EntityPath) }
                    : Array.Empty<Expression<Func<TEntity, string?>>>();

                // المفتاح هو اسم الخاصية في الـ DTO (مطابق لـ data: 'nameAr' في site.js)
                cols[prop.Name] = new ColumnSpec<TEntity>
                {
                    Name = prop.Name, SortKey = sortKey, SearchKeys = searchKeys
                };
            }

            return new EntitySpec<TEntity, TDto>
            {
                BaseQuery = baseQuery,
                Projection = projection,
                DefaultSortKey = defaultSort,
                DefaultSortAscending = defaultAsc,
                Columns = cols
            };
        }

        static Expression<Func<TEntity, object?>> BuildObjectSelector<TEntity>(string path)
        {
            var p = Expression.Parameter(typeof(TEntity), "e");
            Expression body = p;
            try
            {
                foreach (var seg in path.Split('.')) body = Expression.PropertyOrField(body, seg);
            }
            catch (ArgumentException)
            {
                throw new ArgumentException($"[SpecAutoBuilder] فشل في بناء المسار '{path}' للكيان '{typeof(TEntity).Name}'. تأكد من صحة [ColumnMap].");
            }
            return Expression.Lambda<Func<TEntity, object?>>(Expression.Convert(body, typeof(object)), p);
        }

        static Expression<Func<TEntity, string?>> BuildStringSelector<TEntity>(string path)
        {
            var p = Expression.Parameter(typeof(TEntity), "e");
            Expression body = p;
            try
            {
                foreach (var seg in path.Split('.')) body = Expression.PropertyOrField(body, seg);
            }
            catch (ArgumentException)
            {
                throw new ArgumentException($"[SpecAutoBuilder] فشل في بناء المسار '{path}' للكيان '{typeof(TEntity).Name}'. تأكد من صحة [ColumnMap].");
            }

            if (body.Type != typeof(string))
            {
                // ملاحظة: يُفضل أن تكون الحقول Searchable من نوع string فقط
                body = Expression.Call(body, nameof(object.ToString), Type.EmptyTypes);
            }
            return Expression.Lambda<Func<TEntity, string?>>(body, p);
        }
    }
}
