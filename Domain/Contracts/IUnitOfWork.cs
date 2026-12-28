using Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Contracts
{
    public interface IUnitOfWork
    {
        IGenericRepository<T,Tkey> GetRepository<T,Tkey>() where T : BaseEntity<Tkey>;
        Task<int> SaveChangesAsync(CancellationToken ct = default);
    }
}
