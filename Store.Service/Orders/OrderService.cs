using AutoMapper;
using Microsoft.AspNetCore.Connections;
using Store.Domain.Contracts;
using Store.Domain.Entities.Orders;
using Store.Domain.Entities.Products;
using Store.Domain.Exceptions.BadRequest;
using Store.Domain.Exceptions.NotFound;
using Store.Service.Abstraction.Orders;
using Store.Shared.Dtos.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Service.Orders
{
    public class OrderService(IUnitOfWork unitOfWork,IMapper mapper,IBasketRepository basketRepository) : IOrderService
    {
        public async Task<OrderResponse> CreateOrderAsync(string userEmail, OrderRequest orderRequest)
        {


            var deliveryMethod = await unitOfWork.GetGenaricRepository<DeliveryMethod, int>().GetByIdAsync(orderRequest.deliveryMethodId);
            if (deliveryMethod is null) throw new DeliveryMethodNotFound(orderRequest.deliveryMethodId);

            var shippingAddress =mapper.Map<OrderAddress>(orderRequest.ShippingAddress);

            var basket = await basketRepository.GetAsync(orderRequest.BasketId);
            if (basket is null) throw new BasketNotFound(basket.Id);


            var orderItems = new List<OrderItem>();

            foreach (var item in basket.Items) 
            {

                var product = await unitOfWork.GetGenaricRepository<Product,int>().GetByIdAsync(item.Id);
                if (product is null) throw new ProductNotFoundException(product.Id);
                if (product.Price != item.Price)  item.Price = product.Price; 

                var productitem = mapper.Map<ProductItemOrdered>(item);

                orderItems.Add(new OrderItem  //pi_3T5ct4KhpJwlWno80UF5svRk
                {
                    Product = productitem,
                    Price = item.Price,
                    Quantity = item.Quantity,
                });
            }

           var subTotal =  orderItems.Sum(x => x.Price*x.Quantity);

           var order = new Order(userEmail, shippingAddress, deliveryMethod, orderItems, subTotal,basket.PaymentIntentId);

           await unitOfWork.GetGenaricRepository<Order, Guid>().AddAsync(order);

           var count = await unitOfWork.SaveChangesAsync();
            if (count <= 0) throw new OrderBadRequestException();

            return mapper.Map<OrderResponse>(order);
            
        }
        public async Task<IEnumerable<DeliveryMethodDto>> GetAllDeliveryMethod()
        {
            var deliveryMethods = await unitOfWork.GetGenaricRepository<DeliveryMethod,int>().GetAllAsync();
            if (deliveryMethods is null) throw new DeliveryMethodsNotfoundException();

            return mapper.Map<IEnumerable<DeliveryMethodDto>>(deliveryMethods);

        }
        public async Task<OrderResponse> GetOrderForUser(string userEmail, Guid orderId)
        {
            var spec = new OrderSpacefication(userEmail,orderId);
           var order = await unitOfWork.GetGenaricRepository<Order, Guid>().GetByIdAsync(spec, orderId);
            if (order is null) throw new OrderNotFoundException();

            return mapper.Map<OrderResponse>(order);
        }
        public async Task<IEnumerable<OrderResponse>> GetOrdersForUser(string userEmail)
        {
            var spec = new OrderSpacefication(userEmail);

            var orders = await unitOfWork.GetGenaricRepository<Order,Guid>().GetAllAsync(spec);

            return mapper.Map<IEnumerable<OrderResponse>>(orders);
        }
    }
}
