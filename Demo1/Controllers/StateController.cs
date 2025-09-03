using Microsoft.AspNetCore.Mvc;

namespace Demo.Controllers
{
    public class StateController : Controller
    {



        public IActionResult SetSession()
        {
            HttpContext.Session.SetString("Name", "Youssef");
            HttpContext.Session.SetInt32("Age", 22);

            return Content("Session Setted Sucessfully");
        }
        public IActionResult GetSession() {

            int? age = HttpContext.Session.GetInt32("Age");

            string? name = HttpContext.Session.GetString("Name");

            return Content($"Name={name} \t Age={age}");
        }

        public IActionResult SetCookie()
        {
            HttpContext.Response.Cookies.Append("Name", "Youssef");
            HttpContext.Response.Cookies.Append("Age", "22", new CookieOptions() { 
                Expires = DateTimeOffset.Now.AddDays(1)
            });

            return Content("Cookie Setted Sucessfully");
        }

        public IActionResult GetCookie()
        {
            string? name = HttpContext.Request.Cookies["Name"];
            string? age = HttpContext.Request.Cookies["Age"];
            return Content($"Name={name} \t Age={age}");
        }
    }
}
