using Microsoft.AspNetCore.Mvc.Filters;

namespace Demo.Filters
{
    public class DuringActionFilter : IActionFilter
    {
        public void OnActionExecuted(ActionExecutedContext context)
        {
            // before action result
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            // before action execute
        }
    }
}
