using Microsoft.EntityFrameworkCore;
using Store.Domain.Contracts;
using Store.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Persistence
{
    public static class SpecificatinEvaluator
    {
        public static IQueryable<TEntity> GetQuery<TEntity, TKey>(IQueryable<TEntity> QueryInput, ISpacefication<TEntity, TKey>? spec) where TEntity : BaseEntity<TKey>
        {
            //context.Products.Include(b => b.Brand).Include(t => t.Type).ToListAsync();

            var query = QueryInput;

            //Filter
            if (spec.Criteria is not null)
            {
                query = QueryInput.Where(spec.Criteria);
            }

            //Order
            if (spec.OrderByDesc is not null)
            {
                query = query.OrderByDescending(spec.OrderByDesc);

            }
            else if(spec.OrderBY is not null) 
            {
                query = query.OrderBy(spec.OrderBY);
            }

            //Pagination
            if (spec.IsPageination)
            {
               query = query.Skip(spec.Skip.Value).Take(spec.Take.Value);
            }

            if (spec.Includes is not null)
            {
                query = spec.Includes.Aggregate(query, (query, includes) => query.Include(includes));
            }

            
            return query;
        }
    }
}
