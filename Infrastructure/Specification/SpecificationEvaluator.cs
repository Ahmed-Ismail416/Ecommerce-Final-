using Domain.Common;
using Domain.Contracts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Specification
{
    internal class SpecificationEvaluator<T,TKey> where T :BaseEntity<TKey>
    {
        public static IQueryable<T> CreateQuery(IQueryable<T> inputQuery, ISpecification<T,TKey> spec)
        {
            var query = inputQuery;
            // criteria
            if(spec.Criteria is not null)
            {
                query = query.Where(spec.Criteria);
            }


            // 2. تطبيق الـ OrderBy
            if (spec.OrderBy != null)
            {
                query = query.OrderBy(spec.OrderBy);
            }else if (spec.OrderByDescending != null)
            {
                query = query.OrderByDescending(spec.OrderByDescending);
            }

            //includes
            if (spec.Includes is not null)
            {
                query = spec.Includes.Aggregate(query, (current, next) => current.Include(next));
            }
            // pagination

            if(spec.IsPagingEnabled)
            {
                query = query.Skip(spec.Skip).Take(spec.Take);
            }
            return query;
        }
    }
}
