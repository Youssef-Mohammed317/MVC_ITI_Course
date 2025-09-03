using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Demo.Filters
{
    public class HandleErrorAttribute : Attribute, IExceptionFilter//IFilterMetadata
    {
        public void OnException(ExceptionContext context)
        {
            //throw new NotImplementedException();

            ContentResult contentResult = new ContentResult();

            contentResult.Content = "I Handle Error " + context.Exception.Message;

            context.Result = contentResult;

        }
    }
}
