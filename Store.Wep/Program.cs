
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Store.Domain.Contracts;
using Store.Persistence;
using Store.Persistence.Data.Context;
using Store.Persistence.Repositoris;
using Store.Service;
using Store.Service.Abstraction;
using Store.Service.ProductProfiles;
using Store.Shared.ErrorsModels;
using Store.Wep.Extensions;
using Store.Wep.Middlewares;
using System.Threading.Tasks;

namespace Store.Wep
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddAllService(builder.Configuration);


            var app = builder.Build();


            await app.AddAllMiddlewaresAsync();

           
            app.Run();
        }
    }
}
