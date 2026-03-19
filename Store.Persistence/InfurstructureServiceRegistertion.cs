using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using Store.Domain.Contracts;
using Store.Domain.Entities.Identitys;
using Store.Persistence.Data.Context;
using Store.Persistence.Repositoris;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Store.Persistence
{
    public static class InfurstructureServiceRegistertion
    {
        public static IServiceCollection AddInfurstructureService(this IServiceCollection services,IConfiguration configuration)
        {

            services.AddDbContext<StoreDbContext>(option =>
            {
                option.UseSqlServer(configuration.GetConnectionString("DefultConnection"));
            });

            services.AddDbContext<IdentityStoreDbContext>(option =>
            {
                option.UseSqlServer(configuration.GetConnectionString("IdentityDbConnection"));
            });

            services.AddIdentityCore<AppUser>(option => 
            {
                option.User.RequireUniqueEmail = true;

            }).AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<IdentityStoreDbContext>();

            services.AddScoped<IDbIntilizer, DbIntilizer>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddSingleton<IConnectionMultiplexer>((serviceProvider) =>
            ConnectionMultiplexer.Connect(configuration.GetConnectionString("RedisConnection"))
            );
            services.AddScoped<IBasketRepository,BasketRepository>();

            return services;
        }
    }
}
