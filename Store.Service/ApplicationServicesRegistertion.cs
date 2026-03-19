using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Store.Service.Abstraction;
using Store.Service.MappingProfiles;
using Store.Service.MappingProfiles.Baskets;
using Store.Service.ProductProfiles;
using Store.Shared.Options.Autrization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Service
{
    public static class ApplicationServicesRegistertion
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services,IConfiguration configuration) 
        {
            var jwtOptions = configuration.GetSection("JWTOptions");
            services.AddScoped<IServiceManger, ServiceManger>();
            services.AddAutoMapper(m => m.AddProfile(new ProductProfile(configuration)));
            services.AddAutoMapper(m => m.AddProfile(new ProductBrandProfile()));
            services.AddAutoMapper(m => m.AddProfile(new ProductTypeProfile()));
            services.AddAutoMapper(m => m.AddProfile(new BasketProfile()));
            services.AddAutoMapper(m => m.AddProfile(new OrdersProfiles()));
            services.AddAutoMapper(m => m.AddProfile(new AccountProfile()));

            services.Configure<JwtOptions>(configuration.GetSection("JWTOptions"));

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = "Bearer";
                options.DefaultChallengeScheme = "Bearer";
            }).AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtOptions["Issuer"],
                    ValidateAudience = true,
                    ValidAudience = jwtOptions["Audience"],
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions["Key"])),
                    ValidateLifetime = true,

                };
            });

            services.AddCors( options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
                });
            });

            return services;

        }
    }
}
