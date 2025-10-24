using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using VuexyBase.Application.Application.ViewModels.DataTables.cs;

namespace VuexyBase.Application.Application.Infrastructure.DataTables
{
    /// <summary>
    /// المحرك الرئيسي الذي ينفذ كل منطق DataTable
    /// </summary>
    public static class DataTableEngine
    {
        public static async Task<DataTableResponseModel> HandleAsync<TEntity, TDto>(
            IQueryable<TEntity> dbSet,
            EntitySpec<TEntity, TDto> spec,
            DataTableRequestModel request,
            CancellationToken ct = default)
            where TEntity : class
        {
            // 1. تطبيق الكويري الأساسي (Includes/Filtes الأولية)
            var query = spec.BaseQuery(dbSet.AsNoTracking());

            // 2. حساب العدد الإجمالي
            var totalRecords = await query.CountAsync(ct);

            // 3. تطبيق فلتر الحالة (متوافق مع site.js v2.7.0)
            if (typeof(TEntity).GetProperty("IsActive") != null && 
                !string.IsNullOrWhiteSpace(request.Status) && 
                bool.TryParse(request.Status, out bool isActive))
            {
                query = query.Where(BuildActiveFilter<TEntity>(isActive));
            }

            // 4. تطبيق البحث العام (Search)
            var searchQuery = request.SearchValue?.Trim();
            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                query = ApplySearch(query, spec.Columns.Values, searchQuery);
            }

            // 5. حساب العدد بعد الفلترة
            var filteredRecords = await query.CountAsync(ct);

            // 6. تطبيق الترتيب (Sort)
            var sortColumnName = request.GetSortColumnName();
            var sortAscending = (request.SortDirection ?? "asc") == "asc";
            query = ApplySort(query, spec, sortColumnName, sortAscending);

            // 7. تطبيق الـ Projection والـ Pagination
            var pagedData = await query
                .Select(spec.Projection) // تطبيق الـ Select
                .Skip(request.Start)
                .Take(request.Length > 0 ? request.Length : int.MaxValue) // (site.js) قد يرسل -1 للـ "الكل"
                .ToListAsync(ct);

            // 8. إرجاع الرد
            return new DataTableResponseModel
            {
                Draw = request.Draw,
                RecordsTotal = totalRecords,
                RecordsFiltered = filteredRecords,
                Data = pagedData
            };
        }

        // --- الدوال المساعدة ---

        private static Expression<Func<TEntity, bool>> BuildActiveFilter<TEntity>(bool isActive)
        {
            var p = Expression.Parameter(typeof(TEntity), "e");
            var prop = Expression.Property(p, "IsActive");
            var constant = Expression.Constant(isActive);
            var body = Expression.Equal(prop, constant);
            return Expression.Lambda<Func<TEntity, bool>>(body, p);
        }

        private static IQueryable<TEntity> ApplySearch<TEntity>(
            IQueryable<TEntity> query, 
            IEnumerable<ColumnSpec<TEntity>> columns, 
            string searchQuery)
        {
            var p = Expression.Parameter(typeof(TEntity), "e");
            var searchableKeys = columns.SelectMany(c => c.SearchKeys).Where(k => k != null).ToList();
            
            if (!searchableKeys.Any()) return query;

            var containsMethod = typeof(string).GetMethod("Contains", new[] { typeof(string) });
            var searchValueConstant = Expression.Constant(searchQuery);

            Expression? combinedBody = null;
            foreach (var keySelector in searchableKeys)
            {
                var body = ExpressionReplacer.Replace(keySelector.Body, keySelector.Parameters[0], p);
                var containsCall = Expression.Call(body, containsMethod!, searchValueConstant);
                combinedBody = combinedBody == null ? (Expression)containsCall : Expression.OrElse(combinedBody, containsCall);
            }

            if (combinedBody != null)
            {
                var finalLambda = Expression.Lambda<Func<TEntity, bool>>(combinedBody, p);
                query = query.Where(finalLambda);
            }

            return query;
        }

        private static IQueryable<TEntity> ApplySort<TEntity, TDto>(
            IQueryable<TEntity> query, 
            EntitySpec<TEntity, TDto> spec, 
            string? sortColumnName, 
            bool ascending)
        {
            Expression<Func<TEntity, object?>>? sortKey = null;

            if (sortColumnName != null && 
                spec.Columns.TryGetValue(sortColumnName, out var colSpec) && 
                colSpec.SortKey.Body.NodeType != ExpressionType.Constant) // (e => null)
            {
                sortKey = colSpec.SortKey;
            }

            sortKey ??= spec.DefaultSortKey;
            ascending = (sortKey == spec.DefaultSortKey) ? spec.DefaultSortAscending : ascending;

            return ascending ? query.OrderBy(sortKey) : query.OrderByDescending(sortKey);
        }

        private class ExpressionReplacer : ExpressionVisitor
        {
            private readonly Expression _oldExpr, _newExpr;
            private ExpressionReplacer(Expression oldExpr, Expression newExpr) { _oldExpr = oldExpr; _newExpr = newExpr; }
            public static Expression Replace(Expression body, Expression oldExpr, Expression newExpr) => new ExpressionReplacer(oldExpr, newExpr).Visit(body);
            public override Expression Visit(Expression? node) => node == _oldExpr ? _newExpr : base.Visit(node)!;
        }
    }
}
