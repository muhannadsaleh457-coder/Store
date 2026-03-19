using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Store.Service.Abstraction;
using Store.Shared.Dtos.Account;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Store.Presentaion
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(IServiceManger serviceManger) :ControllerBase
    {
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDto dto)
        {
           var result = await serviceManger.AuthService.LoginAsync(dto);

            return Ok(result);
        }
        [HttpPost("register")]
        public async Task<IActionResult> Signup(SignupRequestDto dto)
        {
            var result = await serviceManger.AuthService.SignupAsync(dto);

            return Ok(result);
        }

        [HttpGet("CheckEmailExists")]
        
        public async Task<IActionResult> CheckEmailExistsAsync(string email)
        {

           var result = await serviceManger.AuthService.CheckEmailExistsAsync(email);

            return Ok(result);
        }

        [HttpGet("GetCurrentUser")]
        [Authorize]
        public async Task<IActionResult> GetCurrentUserAsync()
        {
            var email = User.FindFirst(ClaimTypes.Email);

            var result = await serviceManger.AuthService.GetCurrentUserAsync(email.Value);

            return Ok(result);
        }

        [HttpGet("GetcurrentUserAddress")]
        [Authorize]
        public async Task<IActionResult> GetcurrentUserAddressAsync()
        {
            var email = User.FindFirst(ClaimTypes.Email);

            var result = await serviceManger.AuthService.GetcurrentUserAddressAsync(email.Value);

            return Ok(result);
        }

        [HttpPut("UpdatecurrentUserAddress")]
        [Authorize]
        public async Task<IActionResult> UpdateCurrentUserAddress(AddressDto address)
        {
            var email = User.FindFirst(ClaimTypes.Email);

            var result = await serviceManger.AuthService.UpdateCurrentUserAddressAsync(address,email.Value);

            return Ok(result);
        }
    }
}
