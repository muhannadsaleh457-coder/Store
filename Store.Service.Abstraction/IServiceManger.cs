using Store.Domain.Contracts;
using Store.Service.Abstraction.Account;
using Store.Service.Abstraction.Baskets;
using Store.Service.Abstraction.Orders;
using Store.Service.Abstraction.Payments;
using Store.Service.Abstraction.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Service.Abstraction
{
    public interface IServiceManger
    {
        public IProductService ProductService { get; }
        public IBasketService BasketService { get;  }
        public IAuthService AuthService { get;  }
        public IOrderService OrderService { get; }
        public IPaymentService PaymentService { get; }
    }
}
