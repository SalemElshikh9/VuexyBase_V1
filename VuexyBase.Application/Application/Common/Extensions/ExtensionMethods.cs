using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VuexyBase.Application.Common.Results;
using VuexyBase.Application.Application.Common.Results;

namespace VuexyBase.Application.Application.Common.Extensions
{
    public static class ExtensionMethods
    {

        public static async Task<Paging<T>> Paginate<T>(this IQueryable<T> query, int pageNumber, int pageSize) where T : class
        {
            var pagin= new Paging<T>
            {
                Pagination = new PagingDetails
                {
                    recordsTotal = query.Count(),
                    PageSize = pageSize,
                    CurrentPage = pageNumber
                }
            };
            if (pagin.Pagination.recordsTotal > 0)
                pagin.Result = await query
                    .AsNoTracking()
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

            return pagin;
        }

        public static async Task<ListResultViewModel<T>> PaginateViewModel<T>(this IQueryable<T> query, int pageNumber, int pageSize) where T : class
        {
            var totalCount = await query.CountAsync();
            
            var result = new ListResultViewModel<T>
            {
                Pagination = new PagingDetails
                {
                    recordsTotal = totalCount,
                    PageSize = pageSize,
                    CurrentPage = pageNumber
                }
            };

            if (totalCount > 0)
            {
                result.Items = await query
                    .AsNoTracking()
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();
            }

            return result;
        }
    }
}
