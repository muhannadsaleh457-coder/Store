using Microsoft.AspNetCore.Mvc;
using Store.Domain.Contracts;
using Store.Persistence;
using Store.Service;
using Store.Shared.ErrorsModels;
using Store.Wep.Middlewares;

namespace Store.Wep.Extensions
{
    public static class ExtensionMethod
    {
        public static IServiceCollection AddAllService (this IServiceCollection services , IConfiguration configuration)
        {
            services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

            services.AddInfurstructureService(configuration);

            services.AddApplicationServices(configuration);

            services.Configure<ApiBehaviorOptions>(config =>
            {
                config.InvalidModelStateResponseFactory = (actionContext) =>
                {
                    var errors = actionContext.ModelState.Where(m => m.Value.Errors.Any());
                    var valdtionErrors = errors.Select(m => new validationErros()
                    {
                        field = m.Key,
                        errors = m.Value.Errors.Select(e => e.ErrorMessage)
                    }).ToList();

                    var response = new ValidationErrorResponse()
                    {
                        Errors = valdtionErrors
                    };
                    return new BadRequestObjectResult(response);
                };

            });

            return services;
        }

        public static async Task<WebApplication> AddAllMiddlewaresAsync (this WebApplication app)
        {
            app.UseMiddleware<HandelExceptionMiddleware>();

            app.UseStaticFiles();

            using var scope = app.Services.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IDbIntilizer>();
            await service.DbIntilizeAsync();
            await service.IdentityDbIntilizeAsync();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseCors("AllowAll");

            app.UseAuthentication();
            app.UseAuthorization();

           

            

            app.MapControllers();

             return app;

        }



    }
}
