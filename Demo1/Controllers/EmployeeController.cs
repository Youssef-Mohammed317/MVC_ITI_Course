using Demo.ViewModel;
using Demo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Demo.Repositories;

namespace Demo.Controllers
{
    public class EmployeeController : Controller
    {
        //ITIContext context = new ITIContext();
        IDepartmentRepository departmentRepository;
        IEmployeeRepository employeeRepository;
        public EmployeeController(IDepartmentRepository deptRepo,IEmployeeRepository empRepo)
        {
            departmentRepository = deptRepo; //new DepartmentRepository();
            employeeRepository = empRepo; //new EmployeeRepository();
        }

        public IActionResult Index()
        {
            //return View("Index", context.Employees.ToList());
            return View("Index", employeeRepository.GetAll());
        }
        public IActionResult Add()
        {
            //return View("Add", new EmpWithDeptListViewModel() { Departments = context.Departments.ToList() });
            return View("Add", new EmpWithDeptListViewModel() { Departments = departmentRepository.GetAll() });
        }
        public IActionResult SaveAdd(EmpWithDeptListViewModel emp)
        {
            if (ModelState.IsValid == true)
            {
                var data = new Employee()
                {
                    Name = emp.Name,
                    Address = emp.Address,
                    DepartmentId = emp.DepartmentId,
                    ImageUrl = emp.ImageUrl,
                    JobTitle = emp.JobTitle,
                    Salary = emp.Salary,
                };
                //data.Department = context.Departments.FirstOrDefault(x => x.Id == emp.DepartmentId)!;
                //data.Department = departmentRepository.GetById(emp.DepartmentId)!;
                //context.Employees.Add(data);
                employeeRepository.Add(data);
                //context.SaveChanges()
                employeeRepository.Save();
                return RedirectToAction("Index");
            }
            return View("Add", emp);
        }
        public IActionResult Edit(int id)
        {
            //var emp = context.Employees.FirstOrDefault(x => x.Id == id);
            var emp =  employeeRepository.GetById(id);
            if (emp == null)
            {
                return RedirectToAction("Index");
            }

            var data = new EmpWithDeptListViewModel()
            {
                Id = id,
                Name = emp.Name,
                Address = emp.Address,
                DepartmentId = emp.DepartmentId,
                ImageUrl = emp.ImageUrl,
                JobTitle = emp.JobTitle,
                Salary = emp.Salary,
                Departments = departmentRepository.GetAll() //context.Departments.ToList(),
            };

            return View("Edit", data);
        }
        [HttpPost]
        public IActionResult SaveEdit(EmpWithDeptListViewModel data, int id)
        {
            if (ModelState.IsValid == true)
            {
                var emp = employeeRepository.GetById(id); //context.Employees.FirstOrDefault(x => x.Id == id);
                emp.Name = data.Name;
                emp.Address = data.Address;
                emp.DepartmentId = data.DepartmentId;
                emp.ImageUrl = data.ImageUrl;
                emp.JobTitle = data.JobTitle;
                emp.Salary = data.Salary;
                emp.Department = departmentRepository.GetById(data.DepartmentId); //context.Departments.FirstOrDefault(x => x.Id == data.DepartmentId);
                //context.SaveChanges();
                employeeRepository.Save();
                   

                return RedirectToAction("Index");
            }
            return RedirectToAction("Edit", data);
        }


        public IActionResult Details(int id)
        {
            Employee employee = employeeRepository.GetById(id); //context.Employees.FirstOrDefault(e => e.Id == id);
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
            //Employee employee = context.Employees.Include(e => e.Department)
            //    .FirstOrDefault(e => e.Id == id);
            Employee employee = employeeRepository.GetByIdWithDepartment(id);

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


        public IActionResult EmpCard(int id)
        {
            Employee employee = employeeRepository.GetById(id); //context.Employees.FirstOrDefault(e => e.Id == id);
          
            return PartialView("_EmpPartial", employee);
        }

        public IActionResult GetEmpsByDeptId(int deptID)
        {
            List<Employee> employees = employeeRepository.GetByDepartmentId(deptID);

            return Json(employees);
        }
    }
}
