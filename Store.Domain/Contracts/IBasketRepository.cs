using Store.Domain.Entities.Baskets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Domain.Contracts
{
    public interface IBasketRepository
    {
        Task<CustomerBasket> CreateAsync(CustomerBasket basket, TimeSpan duration);
        Task<CustomerBasket> GetAsync(string key);
        Task<bool> DeleteAsync(string key);
    }
}
