using Domain.Common;
using Domain.Contracts;
using Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace Infrastructure.Repositories
{
    internal class UnitOfWork(StoreDbContext dbcontext): IUnitOfWork
    {
        private readonly Dictionary<Type, object> Repos = [];   
        public IGenericRepository<T, Tkey> GetRepository<T, Tkey>() where T : BaseEntity<Tkey>
        {
            var type = typeof(T);
            if (Repos.TryGetValue(type, out object? value))
                return (IGenericRepository<T, Tkey>)value;
            var repo = new GenericRepository<T, Tkey>(dbcontext);
            Repos[type] = repo;
            return repo;
        }

        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
            => await dbcontext.SaveChangesAsync(ct);
    }
}
