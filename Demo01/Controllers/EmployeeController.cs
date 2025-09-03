using Demo.ViewModel;
using Demo01.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Demo.Controllers
{
    public class EmployeeController : Controller
    {
        ITIContext context = new ITIContext();
        public IActionResult Details(int id)
        {
            Employee employee = context.Employees.FirstOrDefault(e => e.Id == id);
            string message = $"Employee ID = {id}";
            int temprature = 40;
            List<string> skills = new List<string>() { "C#", "SQL Server", "ASP.NET MVC" };
            ViewData["Message"] = message;
            ViewData["Temprature"] = temprature;
            ViewData["Skills"] = skills;
            ViewData["Employee"] = employee;
            ViewData.Add("Message2", "Employee Details Page");
            ViewBag.Color = "Red";
            ViewData.Model = employee;

            return View("Details");//,employee);
        }

        public IActionResult DetailsViewModel(int id)
        {
            Employee employee = context.Employees.Include(e=>e.Department)
                .FirstOrDefault(e => e.Id == id);

            var viewModel = new EmpDeptColorMsgSkillViewModel
            {
                Message = $"Employee ID = {id}",
                Temprature = 40,
                Skills = new List<string>() { "C#", "SQL Server", "ASP.NET MVC" },
                EmpName = employee.Name,
                DeptName = employee.Department.Name,
                Color = "Red"
            };


            return View("DetailsViewModel", viewModel);
        }
    }
}
