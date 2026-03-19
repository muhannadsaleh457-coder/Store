using AutoMapper;
using Microsoft.Extensions.Configuration;
using Store.Domain.Contracts;
using Store.Domain.Entities.Orders;
using Store.Domain.Exceptions.NotFound;
using Store.Service.Abstraction.Baskets;
using Store.Service.Abstraction.Payments;
using Store.Service.Baskets;
using Store.Shared.Dtos.Baskets;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Service.Payments
{
    public class PaymentService(IUnitOfWork unitOfWork,IBasketRepository basketRepository,IMapper mapper,IConfiguration configuration) : IPaymentService
    {
       public async Task<BasketDto?> CreatePaymentIntentAsync(string BasketId)
        {
            var basket = await basketRepository.GetAsync(BasketId);
            if (basket is null) throw new BasketNotFound(BasketId);

            foreach (var item in basket.Items)
            {
                var product = await unitOfWork.GetGenaricRepository<Store.Domain.Entities.Products.Product, int>().GetByIdAsync(item.Id);
                item.Price = product.Price;
            }


            var itemsCost = basket.Items.Sum(b => b.Price * b.Quantity);

            var deliveryMethod =await unitOfWork.GetGenaricRepository<DeliveryMethod,int>().GetByIdAsync(basket.DeliveryMethodId.Value);
            if (deliveryMethod is null) throw new DeliveryMethodNotFound(basket.DeliveryMethodId.Value);

            var amount = itemsCost + deliveryMethod.Cost;

            StripeConfiguration.ApiKey = configuration["StripeOptions:SecretKey"];

            var paymentIntentService = new PaymentIntentService();

            PaymentIntent paymentIntent;

            if (basket.PaymentIntentId is null)
            {
                var paymentIntentOptions = new PaymentIntentCreateOptions()
                {
                    Amount = (long)amount * 100,
                    Currency = "usd",
                    PaymentMethodTypes = new List<string>() { "card" }
                };

                paymentIntent = await paymentIntentService.CreateAsync(paymentIntentOptions);
            }
            else
            {
                var paymentIntentOptions = new PaymentIntentUpdateOptions()
                {
                    Amount = (long)amount * 100,
                };

               paymentIntent = await paymentIntentService.UpdateAsync(basket.PaymentIntentId,paymentIntentOptions);
            }

            basket.ShippingCost = deliveryMethod.Cost;

            basket.PaymentIntentId = paymentIntent.Id;
            basket.ClientSecret = paymentIntent.ClientSecret;

            var result = await basketRepository.CreateAsync(basket,TimeSpan.FromDays(1));

            return mapper.Map<BasketDto>(result);
        }
    }
}
