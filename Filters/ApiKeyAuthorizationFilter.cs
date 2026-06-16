using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore. Mvc.Filters;

namespace webApi.Filters
{
    public class ApiKeyAuthorizationFilter : IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var apiKey = context.HttpContext.Request.Headers["X-API-KEY"].FirstOrDefault();
            if (apiKey != "your-secret-api-key")
            {
                context.Result = new UnauthorizedObjectResult
                (
                    new 
                    {
                        success = false,
                        message = "Unauthorized: Invalid API Key" 
                    }
                );
            }
        }
    }
}    
