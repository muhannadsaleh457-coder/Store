using Store.Domain.Contracts;
using Store.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Store.Service
{
    public class BaseSpacefication<TEntity, TKey> : ISpacefication<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        
        public List<Expression<Func<TEntity, object>>> Includes { get; set; } = new List<Expression<Func<TEntity, object>>>();
        public Expression<Func<TEntity, bool>>? Criteria { get; set; }
        public int? Skip { get ; set ; }
        public int? Take { get; set ; }
        public Expression<Func<TEntity, object>>? OrderBY { get; set; }
        public Expression<Func<TEntity, object>>? OrderByDesc { get; set; }
        public bool IsPageination { get ; set ; }

        public void AddOrderBy(Expression<Func<TEntity, object>> orderby)
        {
            OrderBY = orderby;
        }
        public void AddOrderByDesc(Expression<Func<TEntity, object>> orderbydesc)
        {
            OrderByDesc = orderbydesc;
        }
        public void ApplyPagination(int? pageIndex , int? pageLimit)
        {
            if (pageIndex is not null || pageLimit is not null)
            {
                 IsPageination = true;
                 Skip = (pageIndex * pageLimit) - pageLimit;
                 Take = pageLimit;
            }
            else
            {
                IsPageination = false;
            }
        }
    }
}
