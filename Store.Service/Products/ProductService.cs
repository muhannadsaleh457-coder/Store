using AutoMapper;
using Store.Domain.Contracts;
using Store.Domain.Entities.Products;
using Store.Domain.Exceptions.NotFound;
using Store.Service.Abstraction.Products;
using Store.Service.Products;
using Store.Shared.Dtos;
using Store.Shared.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Service.Products
{
    public class ProductService(IUnitOfWork unitOfWork, IMapper mapper) : IProductService
    {
        public async Task<int> CountAsync(ProductPramatar pramatar)
        {
            var spec = new ProductCountSpecifications(pramatar);
           var products = await unitOfWork.GetGenaricRepository<Product,int>().GetCountAsync(spec);
        
            return products;
        }

        public async Task<IEnumerable<BrandTypeToResponse>> GetAllBrandAsync()
        {
             var brands = await unitOfWork.GetGenaricRepository<ProductBrand, int>().GetAllAsync();

            if (brands is null) throw new AllsNotFoundExcepsion("There are no Brands !");
            return mapper.Map<IEnumerable<BrandTypeToResponse>>(brands);
        }

        public async Task<IEnumerable<ProductToResponse>> GetAllProductAsync(ProductPramatar Params)
        {
            var spec = new ProductSpecfication(Params);
            var products = await unitOfWork.GetGenaricRepository<Product, int>().GetAllAsync(spec);
            if (products is null) throw new AllsNotFoundExcepsion("There are no products !");
            return mapper.Map<IEnumerable<ProductToResponse>>(products);
           
        }
        
        public async Task<IEnumerable<BrandTypeToResponse>> GetAllTypeAsync()
        {
            var types = await unitOfWork.GetGenaricRepository<ProductType, int>().GetAllAsync();
            if (types is null) throw new AllsNotFoundExcepsion("There are no Cateigoris !");
            return mapper.Map<IEnumerable<BrandTypeToResponse>>(types);
        }

        public async Task<ProductToResponse> GetByIdAsync(int id)
        {
            var spec = new ProductSpecfication(id);
            var product =await unitOfWork.GetGenaricRepository<Product, int>().GetByIdAsync(spec,id);
            if (product is null)  throw new ProductNotFoundException(id);
            return mapper.Map<ProductToResponse>(product);
        }

        
    }
}
