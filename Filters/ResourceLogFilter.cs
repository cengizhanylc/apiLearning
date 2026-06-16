using Microsoft.AspNetCore.Mvc.Filters;

namespace webApi.Filters
{
    public class ResourceLogFilter : IResourceFilter
    {
        public void OnResourceExecuting(ResourceExecutingContext context)
        {
            Console.WriteLine("Resource Filter : istek başladı");
        }

        public void OnResourceExecuted(ResourceExecutedContext context)
        {
            Console.WriteLine("Resource Filter : yanıt gönderildi");
        }
    }
}