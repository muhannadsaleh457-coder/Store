using StackExchange.Redis;
using Store.Domain.Contracts;
using Store.Domain.Entities.Baskets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Store.Persistence.Repositoris
{
    public class BasketRepository(IConnectionMultiplexer connection) : IBasketRepository
    {
        private readonly IDatabase _database = connection.GetDatabase();
        public async Task<CustomerBasket> CreateAsync(CustomerBasket basket, TimeSpan duration)
        {
             var redisValue = JsonSerializer.Serialize(basket);
            var flag =   await _database.StringSetAsync(basket.Id, redisValue, duration);
            if (!flag) return null;

            var result = await GetAsync(basket.Id);

            return result;
        }

        public async Task<bool> DeleteAsync(string key)
        {
           var flag = await _database.KeyDeleteAsync(key); 

            return flag;
        }

        public async Task<CustomerBasket> GetAsync(string key)
        {
           var redisValue = await _database.StringGetAsync(key);

            if (redisValue.IsNullOrEmpty) return null;
           
            var basket = JsonSerializer.Deserialize<CustomerBasket>(redisValue);

            if(basket is null ) return null;

            return basket;
            
           
        }
    }
}
