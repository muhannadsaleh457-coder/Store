using Store.Shared.Dtos;
using Store.Shared.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Service.Abstraction.Products
{
    public interface IProductService
    {
       public Task<IEnumerable<ProductToResponse>> GetAllProductAsync(ProductPramatar pramatar);
       public Task<IEnumerable<BrandTypeToResponse>> GetAllBrandAsync();
       public Task<IEnumerable<BrandTypeToResponse>> GetAllTypeAsync();
       public Task<ProductToResponse> GetByIdAsync(int id);
        public Task<int> CountAsync(ProductPramatar pramatar);
    }
}
