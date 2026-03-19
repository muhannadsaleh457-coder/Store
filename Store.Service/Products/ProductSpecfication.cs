using Store.Domain.Entities.Products;
using Store.Service.Abstraction.Products;
using Store.Shared.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Store.Service.Products
{
    public class ProductSpecfication : BaseSpacefication<Product, int> 
    {
        //GetAllProduct Specfiction
        public ProductSpecfication(ProductPramatar Params)
        {
            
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
            } else
            {
                AddOrderBy(p => p.Name);
            }

            //Take = Pagelimit;

            //Skip = pageIndex;
            ApplyPagination(Params.pageIndex, Params.Pagelimit);

            Criteria = p =>
            (!Params.typeId.HasValue || p.TypeId == Params.typeId)
            &&
            (!Params.brandId.HasValue || p.BrandId == Params.brandId)
            &&
            (string.IsNullOrEmpty(Params.search)|| p.Name.ToLower().Contains(Params.search.ToLower()) );
          
            Includes.Add(b => b.Brand);

            Includes.Add(t => t.Type);
        }

        //GetProduct Specfiction
        public ProductSpecfication(int? Id)
        {
           

            if (Id.HasValue)
            {
                Criteria = p => p.Id == Id;

            }
            Includes.Add(b => b.Brand);
            Includes.Add(t => t.Type);
        }
    }
    
}
