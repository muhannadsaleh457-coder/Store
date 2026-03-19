using Store.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Domain.Contracts
{
    public interface IGenaricRepository<TEntity,TKey> where TEntity : BaseEntity<TKey>
    {
        Task<IEnumerable<TEntity>> GetAllAsync(bool ChangeTracker = false);
        Task<TEntity?> GetByIdAsync(TKey id);
        Task<IEnumerable<TEntity>> GetAllAsync(ISpacefication<TEntity,TKey> spec,bool ChangeTracker = false);
        Task<TEntity?> GetByIdAsync(ISpacefication<TEntity, TKey> spec, TKey id);
        Task AddAsync(TEntity entity);
        Task<int> GetCountAsync(ISpacefication<TEntity, TKey> spec);
        void Update (TEntity entity);
        void Delete(TEntity entity);
    }
}
