using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Domain.Entities.Orders
{
    public class Order : BaseEntity<Guid>
    {

        public Order()
        {
            
        }
        public Order(string userEmail, OrderAddress shipingAddress, DeliveryMethod _deliveryMethod, ICollection<OrderItem> items, decimal subTotal, string? paymentIntentId)
        {
            UserEmail = userEmail;
            ShipingAddress = shipingAddress;
            deliveryMethod = _deliveryMethod;
            Items = items;
            SubTotal = subTotal;
            PaymentIntentId = paymentIntentId;
        }

        public string UserEmail { get; set; }
        public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.Now;
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public OrderAddress ShipingAddress { get; set; }
        public DeliveryMethod deliveryMethod { get; set; }
        public int deliveryMethodId { get; set; }
        public ICollection<OrderItem> Items { get; set; }
        public decimal SubTotal { get; set; } 
        public decimal Total() => SubTotal + deliveryMethod.Cost ;
        public string? PaymentIntentId { get; set; }

    }
}
