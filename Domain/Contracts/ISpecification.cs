using Domain.Common;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Domain.Contracts
{
    public interface ISpecification<T,TKey> where T : BaseEntity<TKey>
    {
        Expression<Func<T, bool>> Criteria{ get; }
        ICollection<Expression<Func<T, object>>> Includes { get; }
        Expression<Func<T, object>>? OrderBy { get; }
        Expression<Func<T, object>>? OrderByDescending { get; }

        // Pagination
        int Take { get; }
        int Skip { get; }
        bool IsPagingEnabled { get; }
    }
}
