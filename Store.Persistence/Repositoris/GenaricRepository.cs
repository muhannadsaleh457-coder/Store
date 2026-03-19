using Microsoft.EntityFrameworkCore;
using Store.Domain.Contracts;
using Store.Domain.Entities;
using Store.Domain.Entities.Products;
using Store.Persistence.Data.Context;
using Store.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Persistence.Repositoris
{
    public class GenaricRepository<TEntity, TKey>(StoreDbContext context) : IGenaricRepository<TEntity,TKey> where TEntity : BaseEntity<TKey>
    {
        public async Task<IEnumerable<TEntity>> GetAllAsync(bool ChangeTracker = false)
        {
            if (typeof(TEntity)==typeof(Product))
            {
                if (ChangeTracker == true)
                {
                    return (IEnumerable<TEntity>) await context.Products.Include(b => b.Brand).Include(t => t.Type).ToListAsync();
                }
                else
                {
                    return (IEnumerable<TEntity>)await context.Products.Include(b => b.Brand).Include(t => t.Type).AsNoTracking().ToListAsync();
                }
            }

            if (ChangeTracker == true)
            {
                return await context.Set<TEntity>().ToListAsync();
            }
            else
            {
                return await context.Set<TEntity>().AsNoTracking().ToListAsync();
            }
        }
        public async Task<TEntity?> GetByIdAsync(TKey id)
        {
            if (typeof(TEntity) == typeof(Product))
            {
                return  await context.Products.Include(b => b.Brand).Include(t => t.Type).FirstOrDefaultAsync(p => p.Id == id as int?  ) as TEntity;
            }
            return await context.Set<TEntity>().FindAsync(id);
        }
        public async Task AddAsync(TEntity entity)
        {
            await context.Set<TEntity>().AddAsync(entity);
        }
        public void Update(TEntity entity)
        {
            context.Set<TEntity>().Update(entity);
        }
        public void Delete(TEntity entity)
        {
            context.Set<TEntity>().Remove(entity);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(ISpacefication<TEntity, TKey> spec, bool ChangeTracker = false)
        {

                if (ChangeTracker == true)
                {
                   return await SpecificatinEvaluator.GetQuery<TEntity,TKey>(queryInput(), spec).ToListAsync();
                }
                else
                {
                    return await SpecificatinEvaluator.GetQuery<TEntity,TKey>(queryInput(), spec) .AsNoTracking().ToListAsync();
                }

        }

        public async Task<TEntity?> GetByIdAsync(ISpacefication<TEntity, TKey> spec, TKey id)
        {

            return await  SpecificatinEvaluator.GetQuery<TEntity, TKey>(queryInput(), spec).FirstOrDefaultAsync();
        }

        public async Task<int> GetCountAsync(ISpacefication<TEntity, TKey> spec)
        {
            return await SpecificatinEvaluator.GetQuery(queryInput(), spec).CountAsync();
        }

        private IQueryable<TEntity> queryInput()
        {
            return context.Set<TEntity>();
        }
    }
}
