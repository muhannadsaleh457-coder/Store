using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Store.Domain.Contracts;
using Store.Domain.Entities.Identitys;
using Store.Service.Abstraction;
using Store.Service.Abstraction.Account;
using Store.Service.Abstraction.Baskets;
using Store.Service.Abstraction.Orders;
using Store.Service.Abstraction.Payments;
using Store.Service.Abstraction.Products;
using Store.Service.Account;
using Store.Service.Baskets;
using Store.Service.Orders;
using Store.Service.Payments;
using Store.Service.Products;
using Store.Shared.Options.Autrization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Service
{
    public class ServiceManger(
        IUnitOfWork unitOfWork,
        IBasketRepository basketRepository,
        IMapper mapper,
        UserManager<AppUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IOptions<JwtOptions> options,
        IConfiguration configuration
        ) : IServiceManger
    {
        public IProductService ProductService { get; } = new ProductService(unitOfWork, mapper);
        public IBasketService BasketService { get; } = new BasketService(basketRepository,mapper);
        public IAuthService AuthService { get; } = new AuthService(userManager, roleManager, options,mapper,unitOfWork);
        public IOrderService OrderService { get; } = new OrderService(unitOfWork,mapper,basketRepository);
        public IPaymentService PaymentService { get; } = new PaymentService(unitOfWork,basketRepository,mapper,configuration);
    }
}
