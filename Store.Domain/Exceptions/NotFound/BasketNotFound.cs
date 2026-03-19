using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Domain.Exceptions.NotFound
{
    public class BasketNotFound(string id) : NotFoundException($"Basket with Id [{id}] Not Found ! ")
    {
    }
}
