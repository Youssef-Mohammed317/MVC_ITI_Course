using Demo01.Models;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Controllers
{
    public class DepartmentController : Controller
    {
        ITIContext context = new ITIContext();
        public IActionResult Index()
        {
            List<Department> departments = context.Departments.ToList();
            return View("Index", departments);
        }
    }
}
