using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Store.Service.Abstraction;
using Store.Shared.Dtos.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Store.Presentaion
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrdersController(IServiceManger serviceManger) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> CreateOrder(OrderRequest orderRequest)
        {
           var userEmail =  User.FindFirst(ClaimTypes.Email)?.Value;

            var result = await serviceManger.OrderService.CreateOrderAsync(userEmail, orderRequest);

            return Ok(result);  

        }

        [HttpGet("deliveryMethods")]
        public async Task<IActionResult> GetAllDeliveryMethod()
        {
          var result = await serviceManger.OrderService.GetAllDeliveryMethod();

            return Ok(result);
        }

        [HttpGet("{id}")]
        
        public async Task<IActionResult> GetOrderForUser(Guid id)
        {
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;

            var result = await serviceManger.OrderService.GetOrderForUser(userEmail, id);

            return Ok(result);
        }

        [HttpGet]

        public async Task<IActionResult> GetOrdersForUser()
        {
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;

            var result = await serviceManger.OrderService.GetOrdersForUser(userEmail);

            return Ok(result);
        }
    }
}
