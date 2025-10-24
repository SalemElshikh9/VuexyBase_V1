using System.Linq.Expressions;

namespace VuexyBase.Application.Application.Infrastructure.DataTables
{
    /// <summary>
    /// مواصفات العمود
    /// </summary>
    public sealed class ColumnSpec<TEntity>
    {
        public required string Name { get; init; }
        public required Expression<Func<TEntity, object?>> SortKey { get; init; }
        public Expression<Func<TEntity, string?>>[] SearchKeys { get; init; } = [];
    }

    /// <summary>
    /// مواصفات الكيان
    /// </summary>
    public sealed class EntitySpec<TEntity, TDto>
    {
        public required Func<IQueryable<TEntity>, IQueryable<TEntity>> BaseQuery { get; init; }
        public required IReadOnlyDictionary<string, ColumnSpec<TEntity>> Columns { get; init; }
        public required Expression<Func<TEntity, TDto>> Projection { get; init; }
        public required Expression<Func<TEntity, object?>> DefaultSortKey { get; init; }
        public bool DefaultSortAscending { get; init; } = true;
    }
}
