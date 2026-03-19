using Store.Shared.Dtos.Baskets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Service.Abstraction.Payments
{
    public interface IPaymentService
    {
        public Task<BasketDto?> CreatePaymentIntentAsync(string BasketId);
    }
}
