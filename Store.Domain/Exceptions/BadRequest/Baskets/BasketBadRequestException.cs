using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Domain.Exceptions.BadRequest.Baskets
{
    public class BasketBadRequestException(string errorMessage) : BadRequestException(errorMessage)
    {
    }
}
