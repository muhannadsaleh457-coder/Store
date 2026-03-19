using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using Store.Domain.Contracts;
using Store.Domain.Entities.Baskets;
using Store.Service.Abstraction;
using System.Text.Json;

namespace Store.Presentaion
{
    public class CasheAttribute : Attribute , IAsyncActionFilter
    {
        
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var database = context.HttpContext.RequestServices.GetRequiredService<IConnectionMultiplexer>().GetDatabase();

            var key = $"{context.HttpContext.Request.Path}{context.HttpContext.Request.QueryString}";
            var result = await database.StringGetAsync(key);

            if (!result.IsNullOrEmpty)
            {
               
                var response = new ContentResult()
                {
                    Content = result,
                    ContentType="application/json",
                    StatusCode=200

                };
                 context.Result = response;
                return;
            }

            var endPoint = await next.Invoke();
            if (endPoint.Result is OkObjectResult objectResult)
            {
                var value = JsonSerializer.Serialize(objectResult.Value);


                await database.StringSetAsync(key, value, TimeSpan.FromMinutes(1));

            }
        }
    }
}