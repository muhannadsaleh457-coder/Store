using AutoMapper;
using Store.Domain.Contracts;
using Store.Domain.Entities.Baskets;
using Store.Domain.Exceptions.BadRequest.Baskets;
using Store.Domain.Exceptions.NotFound;
using Store.Service.Abstraction.Baskets;
using Store.Shared.Dtos.Baskets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Store.Service.Baskets
{
    public class BasketService(IBasketRepository repository,IMapper mapper) : IBasketService
    {
        public async Task<BasketDto> CreateAsync(BasketDto dto, TimeSpan duration)
        {
            var basket = mapper.Map<CustomerBasket>(dto);
            await repository.CreateAsync(basket, duration);
           if (basket is null) throw new BasketBadRequestException("Error When Create Or Update Basket !!");
          var result = mapper.Map<BasketDto>(basket);
            return result;
        }

        public async Task<bool> DeleteAsync(string id)
        {
           var flag = await repository.DeleteAsync(id);
            if(!flag) throw new BasketBadRequestException("Error When Delete Basket !!");
            return flag;
        }

        public async Task<BasketDto> GetAsync(string id)
        {
           var basket = await repository.GetAsync(id);
            if (basket is null) throw new BasketNotFound(id);

            var result = mapper.Map<BasketDto>(basket);

            return result;

        }
    }
}
