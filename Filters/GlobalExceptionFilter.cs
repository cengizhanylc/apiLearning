using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;


namespace webApi.Filters
{
    public class GlobalExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            var errorResponse = new 
            {
                success = false,
                message = "beklenmeyen bir hata oluştu",
                details  = context.Exception.Message
            };

            context.Result = new JsonResult(errorResponse)
            {
                StatusCode = 500
            };
            context.ExceptionHandled = true;
        }
    }
}