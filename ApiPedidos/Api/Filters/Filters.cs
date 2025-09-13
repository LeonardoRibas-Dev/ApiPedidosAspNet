using ApiPedidos.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ApiPedidos.Api.Filters
{
    public class GlobalExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            int statusCode = context.Exception switch
            {
                NotFoundException => 404,
                BusinessException => 400,
                _ => 500
            };

            context.Result = new ObjectResult(new { error = context.Exception.Message })
            {
                StatusCode = statusCode
            };

            context.ExceptionHandled = true;
        }
    }
}
