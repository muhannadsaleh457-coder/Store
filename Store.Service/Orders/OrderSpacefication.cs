using Store.Domain.Entities.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Service.Orders
{
    public class OrderSpacefication : BaseSpacefication<Order,Guid>
    {
        public OrderSpacefication(string? userEmail,Guid? Id)
        {
            if (!string.IsNullOrEmpty(userEmail))
            {
                Criteria = p => p.UserEmail == userEmail && p.Id==Id;
            }

            Includes.Add(p => p.Items);
            Includes.Add(p => p.deliveryMethod);
        }

        public OrderSpacefication(string? userEmail)
        {
            if (!string.IsNullOrEmpty(userEmail))
            {
                Criteria = p => p.UserEmail == userEmail ;
            }

            Includes.Add(p => p.Items);
            Includes.Add(p => p.deliveryMethod);
        }
    }
}
