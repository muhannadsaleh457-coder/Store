using Store.Shared.Dtos.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Service.Abstraction.Orders
{
    public interface IOrderService
    {
        public Task<OrderResponse> CreateOrderAsync(string userEmail, OrderRequest orderRequest);
        public Task<IEnumerable<DeliveryMethodDto>> GetAllDeliveryMethod();
        public Task<OrderResponse> GetOrderForUser(string userEmail,Guid orderId);
        public Task<IEnumerable<OrderResponse>> GetOrdersForUser(string userId);
        
    }
}
