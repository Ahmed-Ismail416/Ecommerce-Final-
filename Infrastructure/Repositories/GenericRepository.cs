using Domain.Common;
using Domain.Contracts;
using Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Specification;

namespace Infrastructure.Repositories
{
    internal class GenericRepository<T, Tkey>(StoreDbContext dbcontext) : IGenericRepository<T, Tkey> where T : BaseEntity<Tkey>
    {
        public void Add(T entity) 
            => dbcontext.Set<T>().Add(entity);

        public Task<int> CountAsync(ISpecification<T, Tkey> spec, CancellationToken ct = default)
            => SpecificationEvaluator<T, Tkey>.CreateQuery(dbcontext.Set<T>(), spec).CountAsync(ct);
        

        public void Delete(T entity) 
            => dbcontext.Set<T>().Remove(entity);


        public async Task<IReadOnlyList<T>> GetAllAsync(ISpecification<T, Tkey> spec, CancellationToken ct = default)
            =>  await SpecificationEvaluator<T, Tkey>.CreateQuery(dbcontext.Set<T>(), spec).ToListAsync(ct );



        public async Task<T?> GetByIdAsync(ISpecification<T,Tkey> spec, CancellationToken ct = default)
        => await SpecificationEvaluator<T, Tkey>.CreateQuery(dbcontext.Set<T>(), spec).FirstOrDefaultAsync(ct );

        public void Update(T entity)  
            => dbcontext.Set<T>().Update(entity);
        
    }
}
