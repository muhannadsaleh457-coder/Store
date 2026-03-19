using Store.Shared.Dtos.Account;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Service.Abstraction.Account
{
    public interface IAuthService
    {
        Task<UserResponseDto> LoginAsync(LoginRequestDto dto);
        Task<UserResponseDto> SignupAsync(SignupRequestDto dto);
        Task<bool> CheckEmailExistsAsync(string email);
        Task<UserResponseDto> GetCurrentUserAsync(string email);
        Task<AddressDto> GetcurrentUserAddressAsync(string email);
       Task<AddressDto> UpdateCurrentUserAddressAsync(AddressDto address,string email);
    }
}
