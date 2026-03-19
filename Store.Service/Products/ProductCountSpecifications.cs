using Store.Domain.Entities.Products;
using Store.Shared.Products;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Service.Products
{
    public class ProductCountSpecifications : BaseSpacefication<Product,int>
    {
        public ProductCountSpecifications(ProductPramatar Params)
        {
            Criteria = p =>
             (!Params.typeId.HasValue || p.TypeId == Params.typeId)
             &&
             (!Params.brandId.HasValue || p.BrandId == Params.brandId)
             &&
             (string.IsNullOrEmpty(Params.search) || p.Name.ToLower().Contains(Params.search.ToLower()));

            if (!string.IsNullOrEmpty(Params.sort))
            {
                switch (Params.sort.ToLower())
                {
                    case "priceasc":
                        AddOrderBy(p => p.Price);
                        break;

                    case "pricedesc":
                        AddOrderByDesc(p => p.Price);
                        break;

                    default:
                        AddOrderBy(p => p.Name);
                        break;
                }
            }
            else
            {
                AddOrderBy(p => p.Name);
            }
        }
    }
}
