using Store.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Shared.Dtos
{
    public class PaginetionResponse<TEntity>
    {
        public PaginetionResponse(int? pageIndex, int? pageLimit, int? count, IEnumerable<TEntity>? products)
        {
            this.pageIndex = pageIndex;
            this.pageLimit = pageLimit;
            this.count = count;
            this.products = products;
        }

        public int? pageIndex { get; set; }
        public int? pageLimit { get; set; }
        public int? count { get; set; }
        public IEnumerable<TEntity>? products { get; set; }

    }
}
