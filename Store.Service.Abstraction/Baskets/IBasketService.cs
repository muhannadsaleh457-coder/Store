using Store.Domain.Entities.Baskets;
using Store.Shared.Dtos.Baskets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Service.Abstraction.Baskets
{
    public interface IBasketService
    {
        Task<BasketDto?> GetAsync(string id);
        Task<BasketDto?> CreateAsync(BasketDto Basket, TimeSpan duration);
        Task<bool> DeleteAsync(string id);
    }
}
