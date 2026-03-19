using AutoMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Store.Domain.Entities.Products;
using Store.Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Service.ProductProfiles
{
    public class ProductProfile : Profile
    {
        public ProductProfile(IConfiguration configuration)
        {
            CreateMap<Product, ProductToResponse>().ForMember(b => b.Brand, o => o.MapFrom(p => p.Brand.Name))
                .ForMember(b => b.Type, o => o.MapFrom(p => p.Type.Name))
                .ForMember(b => b.PictureUrl, o => o.MapFrom(p => $"{configuration["BaseUrl"]}/{p.PictureUrl}"));
        }
    }
}
