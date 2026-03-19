using Microsoft.AspNetCore.Mvc;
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
    public class PaymentsController(IServiceManger serviceManger) : ControllerBase
    {

        [HttpPost("{basketId}")]
        public async Task<IActionResult> CreatePaymentIntent(string basketId)
        {
          var result = await serviceManger.PaymentService.CreatePaymentIntentAsync(basketId);

            return Ok(result);
        }
    }
}
