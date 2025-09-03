using Demo.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Controllers
{
    //[HandleError] // over controller
    public class FilterController : Controller
    {
        //[HandleError] // over This Action
        //[Authorize] // for check for cookie
        public IActionResult Index()
        {
            throw new NotImplementedException("Exciption 1");
            return Content("This is View");
        }
        //[HandleError]
        public IActionResult Index2()
        {
            throw new NotImplementedException("Exciption 2");
            return Content("This is View");
        }
    }
}
