using Store.Domain.Entities.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Shared.Dtos.Orders
{
    public class OrderRequest
    {
        public string BasketId { get; set; }
        public int deliveryMethodId { get; set; }
        public OrderAddressDto ShippingAddress { get; set; }
       
        
    }
}
