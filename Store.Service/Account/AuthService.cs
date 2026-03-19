using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Store.Domain.Contracts;
using Store.Domain.Entities.Identitys;
using Store.Domain.Exceptions.BadRequest.Account;
using Store.Domain.Exceptions.NotFound;
using Store.Domain.Exceptions.UnAuthrizeException.Account;
using Store.Service.Abstraction.Account;
using Store.Shared.Dtos.Account;
using Store.Shared.Options.Autrization;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Store.Service.Account
{
    public class AuthService(
        UserManager<AppUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IOptions<JwtOptions> options,
        IMapper mapper,
        IUnitOfWork unitOfWork
        ) : IAuthService
    {
        public async Task<AddressDto> GetcurrentUserAddressAsync(string email)
        {
           var user = await userManager.Users.Include(a => a.Address).FirstOrDefaultAsync( e => e.Email == email );

            return mapper.Map<AddressDto>(user.Address);
        }

        public async Task<UserResponseDto> GetCurrentUserAsync(string email)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user is null) throw new UserNotFoundException(email);
            var result = new UserResponseDto()
            {
                Email = user.Email,
                DisplayName = user.DisplayName,
                Token = await GenerateTokenAsync(user)
            };
            return result;

        }
        public async Task<AddressDto> UpdateCurrentUserAddressAsync(AddressDto address, string email)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user is null) throw new UserNotFoundException(email);

            if (user.Address is not null)
            {
                user.Address.FirstName = address.FirstName;
                user.Address.LastName = address.LastName;
                user.Address.City = address.City;
                user.Address.Country = address.Country;
                user.Address.Street = address.Street;
            }
            else
            {
                user.Address = new Address()
                {
                    FirstName = address.FirstName,
                    LastName = address.LastName,
                    City = address.City,
                    Country = address.Country,
                    Street = address.Street
                };
            }
            await userManager.UpdateAsync(user);
            await unitOfWork.SaveChangesAsync();

            return mapper.Map<AddressDto>(user.Address);
        }

        public async Task<bool> CheckEmailExistsAsync(string email)
        {
            return await userManager.FindByEmailAsync(email) != null;
        }

        public async Task<UserResponseDto> LoginAsync(LoginRequestDto dto)
        {
            var user = await userManager.FindByEmailAsync( dto.Email );
            if (user is null) throw new LoginUnauthrizeException();

            var flag = await userManager.CheckPasswordAsync(user , dto.Password );
            if(!flag) throw new LoginUnauthrizeException();

            return new UserResponseDto()
            {
                Email = user.Email,
                DisplayName = user.DisplayName,
                Token = await GenerateTokenAsync(user)
            };
        }

       

        public async Task<UserResponseDto> SignupAsync(SignupRequestDto dto)
        {
            var user = new AppUser()
            {
                UserName = dto.UserName,
                DisplayName = dto.DisplayName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
            };

             var result =await userManager.CreateAsync(user,dto.Password);
            if (!result.Succeeded)
            {
                throw new RegisterBadRequestException();
            }


            return new UserResponseDto()
            {
                Email = dto.Email,
                DisplayName = dto.DisplayName,
                Token = await GenerateTokenAsync(user)
            };
        }

        

        private async Task<string> GenerateTokenAsync(AppUser user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.GivenName,user.DisplayName),
                new Claim(ClaimTypes.Email,user.Email),
                new Claim(ClaimTypes.MobilePhone,user.PhoneNumber)
            };

            var roles = await userManager.GetRolesAsync(user);

            foreach (var item in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, item));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.Value.Key));

            var token = new JwtSecurityToken
                (
                issuer: options.Value.Issuer,
                audience: options.Value.Audience,
                expires: DateTime.Now.AddDays(options.Value.Duration),
                claims: claims,
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
                );

            return new JwtSecurityTokenHandler().WriteToken(token);

        }
    }
}
