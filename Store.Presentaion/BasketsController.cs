using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Store.Domain.Entities.Baskets;
using Store.Service;
using Store.Service.Abstraction;
using Store.Shared.Dtos.Baskets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Presentaion
{
    [ApiController]
    [Route("api/[controller]")]
    public class BasketsController(IServiceManger service) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> CreateBasket(BasketDto basket )
        {
           var result = await service.BasketService.CreateAsync(basket,TimeSpan.FromDays(1));

            return Ok(result);

        }

        [HttpGet]
        public async Task<IActionResult> GetBasket(string basketId)
        {

            var result = await service.BasketService.GetAsync(basketId);

            return Ok(result);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteBasket(string basketId) 
        {
            await service.BasketService.DeleteAsync(basketId);

            return NoContent();
        }
    }
}
