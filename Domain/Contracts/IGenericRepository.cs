using Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;
namespace Domain.Contracts
{
    public interface IGenericRepository<T,TKey> where T : BaseEntity<TKey>
    {
        Task<IReadOnlyList<T>> GetAllAsync(ISpecification<T, TKey> spec, CancellationToken ct = default);
        Task<T?> GetByIdAsync(ISpecification<T, TKey> spec, CancellationToken ct = default);
        Task<int> CountAsync(ISpecification<T, TKey> spec, CancellationToken ct = default);
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);

    }
}
