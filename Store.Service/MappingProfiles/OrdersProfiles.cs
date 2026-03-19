using AutoMapper;
using Store.Domain.Entities.Baskets;
using Store.Domain.Entities.Orders;
using Store.Shared.Dtos.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Service.MappingProfiles
{
    public class OrdersProfiles : Profile
    {
        public OrdersProfiles()
        {
            CreateMap<DeliveryMethod, DeliveryMethodDto>();
            CreateMap<OrderAddressDto, OrderAddress>().ReverseMap();

            CreateMap<BasketItem, ProductItemOrdered>().ForMember(pi => pi.ProductId , m => m.MapFrom(i => i.Id));

              CreateMap<Order, OrderResponse>().
                 ForMember(c => c.deliveryMethod, n => n.MapFrom(m => m.deliveryMethod.ShortName))
                .ForMember(j => j.Total, k => k.MapFrom(m => m.Total()));
            
            CreateMap<OrderItem, OrderItemDto>().ForMember(m => m.Id , l => l.MapFrom( k => k.Product.ProductId))
                .ForMember(m => m.ProductName, l => l.MapFrom(k => k.Product.ProductName))
                .ForMember(m => m.PictureUrl, l => l.MapFrom(k => k.Product.PictureUrl));

           
        }
    }
}
