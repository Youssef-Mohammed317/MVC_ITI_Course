using Demo.Models;
using Demo.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Controllers
{
    public class DepartmentController : Controller
    {
        //ITIContext context = new ITIContext();
        IDepartmentRepository departmentRepository;
        public DepartmentController(IDepartmentRepository deptRepo)
        {
            departmentRepository = deptRepo;//new DepartmentRepository();
        }

        public IActionResult Index()
        {
            List<Department> departments = departmentRepository.GetAll(); //context.Departments.ToList();
            return View("Index", departments);
        }
        [HttpGet]
        public IActionResult Add()
        {
            //return View("Add",new Department());
            return View("Add"); // Model will be null throw an exception if not handled in the view
        }
        // Handle Get and Post :: Not recommended
        [HttpPost] // To restrict this action to handle only post request // Common Used For Any Save Data To Database
        //[HttpGet]  // To restrict this action to handle only get request
        public IActionResult SaveAdd(Department dept)
        {
            if (Request.Method == "POST") // For check
            {
                if (dept.Name != null)
                {
                    //context.Departments.Add(dept);
                    //context.SaveChanges();
                    departmentRepository.Add(dept);
                    departmentRepository.Save();
                    //return View("Index", context.Departments.ToList());
                    return RedirectToAction("Index"); // call action from another action
                }
            }
            return View("Add", dept);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            Department dept = departmentRepository.GetById(id); //context.Departments.FirstOrDefault(d => d.Id == id);
            if (dept != null)
                return View("Edit", dept);
            else
                return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult SaveEdit(Department dept)
        {
            if (dept.Name == null)
                return View("Edit", dept);
            else
            {
                Department d = departmentRepository.GetById(dept.Id); //context.Departments.FirstOrDefault(d => d.Id == dept.Id);
                if (d != null)
                {
                    d.Name = dept.Name;
                    d.ManagerName = dept.ManagerName;
                    //context.SaveChanges();
                    departmentRepository.Save();
                }
                return RedirectToAction("Index");
            }
        }

        public IActionResult DeptEmpView()
        {
            return View("DeptEmps",departmentRepository.GetAll());
        }

    }
}
