using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Domain.Exceptions.UnAuthrizeException.Account
{
    public class LoginUnauthrizeException() : UnAuthrizeException("You Ara Not Authrize !")
    {
    }
}
