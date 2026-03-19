using Store.Domain.Contracts;
using Store.Domain.Entities;
using Store.Persistence.Data.Context;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Persistence.Repositoris
{
    public class UnitOfWork(StoreDbContext context) : IUnitOfWork
    {
        public IGenaricRepository<TEntity, TKey> GetGenaricRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
        {
            ConcurrentDictionary<string,object> dictionary = new ConcurrentDictionary<string,object>();

            return (IGenaricRepository<TEntity, TKey>) dictionary.GetOrAdd(typeof(TEntity).Name, new GenaricRepository<TEntity, TKey>(context));
 
        }

        public async Task<int> SaveChangesAsync()
        {
           return await context.SaveChangesAsync();
        }
    }
}
