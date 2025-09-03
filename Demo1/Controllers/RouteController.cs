using Microsoft.AspNetCore.Mvc;

namespace Demo.Controllers
{
    public class RouteController : Controller
    {
        [Route("/r5/{name}/{age:int}",Name ="r5")]
        public IActionResult Method1(string name,int age,string color)
        {
            return Content("M1" + name + age + color);
        }
        public IActionResult Method2()
        {
            return Content("M2");
        }
    }
}
