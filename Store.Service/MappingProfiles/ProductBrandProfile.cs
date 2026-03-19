using AutoMapper;
using Store.Domain.Entities.Products;
using Store.Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Service.ProductProfiles
{
    public class ProductBrandProfile : Profile
    {
        public ProductBrandProfile()
        {
            CreateMap<ProductBrand, BrandTypeToResponse>();

        }
    }
}
