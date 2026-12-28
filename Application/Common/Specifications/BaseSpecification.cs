
using Domain.Common;
using Domain.Contracts;
using System.Linq.Expressions;

namespace Application.Common.Specifications
{
    public abstract class BaseSpecification<T, TKey> : ISpecification<T, TKey> where T : BaseEntity<TKey>
    {
        // Properties
        public Expression<Func<T, bool>> Criteria { get; }

        public ICollection<Expression<Func<T, object>>> Includes { get; } = [];

        public Expression<Func<T, object>>? OrderBy { get; private set; }

        public Expression<Func<T, object>>? OrderByDescending { get; private set; }

        public int Take { get; private set; }

        public int Skip { get; private set; }

        public bool IsPagingEnabled { get; private set; }


        // Constructor
       
        protected BaseSpecification(Expression<Func<T, bool>> criteria)
        {
            Criteria = criteria;
        }


        // Methods
        protected void AddIncludeExpressions(
            Expression<Func<T, object>> includeExpression)
        {
            Includes.Add(includeExpression);
        }

        protected void ApplyOrderBy(Expression<Func<T, object>> orderby)
        {
            OrderBy = orderby;
        }

        protected void ApplyOrderByDesc(Expression<Func<T, object>> orderbyDesc)
        {
            OrderByDescending = orderbyDesc;
        }

        protected void ApplyPagination(int pageSize , int pageIndex)
        {
            Take = pageSize;
            Skip = pageSize  * (pageIndex - 1);
            IsPagingEnabled = true;
        }
    }
}
