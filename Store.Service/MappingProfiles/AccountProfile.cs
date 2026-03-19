using AutoMapper;
using Store.Domain.Entities.Identitys;
using Store.Shared.Dtos.Account;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Service.MappingProfiles
{
    public class AccountProfile : Profile
    {
        public AccountProfile()
        {
          CreateMap<Address,AddressDto>().ReverseMap();
        }
    }
}
