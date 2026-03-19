using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Store.Domain.Exceptions.BadRequest;
using Store.Domain.Exceptions.NotFound;
using Store.Domain.Exceptions.UnAuthrizeException;
using Store.Shared.ErrorsModels;

namespace Store.Wep.Middlewares
{
    public class HandelExceptionMiddleware(RequestDelegate next)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                
                await next.Invoke(context);
                

                if (context.Response.StatusCode== 404)
                {
                    var response = new ErrorDetails()
                    {
                        statusCode=404,
                        Descreption = $"The Route {context.Request.Path} Was Not Found !!"
                    };
                    await context.Response.WriteAsJsonAsync(response); 
                }
       
            }
            catch (Exception ex)
            {

                context.Response.StatusCode = ex switch
                {
                    NotFoundException => StatusCodes.Status404NotFound,
                    BadRequestException => StatusCodes.Status400BadRequest,
                    UnAuthrizeException => StatusCodes.Status401Unauthorized,
                    _ => StatusCodes.Status500InternalServerError
                };
                context.Response.ContentType = "application/json";

                var response = new ErrorDetails()
                {
                    statusCode = context.Response.StatusCode,
                    Descreption = ex.Message
                };

                await context.Response.WriteAsJsonAsync(response);
            }
        }

        
    }
}
