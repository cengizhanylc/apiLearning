using System.Diagnostics;
using Microsoft.AspNetCore.Mvc.Filters;

namespace webApi.Filters
{
    public class ActionLogFilter : IActionFilter
    {
        private Stopwatch _stopwatch;

        public ActionLogFilter(Stopwatch stopwatch)
        {
            _stopwatch = new Stopwatch();
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            _stopwatch = Stopwatch.StartNew();
            Console.WriteLine("Action Başladı" + context.ActionDescriptor.DisplayName);
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            _stopwatch.Stop();
            Console.WriteLine("Action Bitti. Süre: " + _stopwatch.ElapsedMilliseconds + " ms");
        }
    }
}