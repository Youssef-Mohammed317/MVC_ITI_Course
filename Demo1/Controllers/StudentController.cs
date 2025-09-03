using Demo.Models;
using Demo.Repositories;
using Demo.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Controllers
{
    public class StudentController : Controller
    {
        //ITIContext context = new ITIContext();
        IStudentRepository studentRepository;
        IDepartmentRepository departmentRepository;
        public StudentController(IStudentRepository stdRepo, IDepartmentRepository deptRepo) 
        {
            studentRepository = stdRepo; //new StudentRepository();
            departmentRepository = deptRepo; //new DepartmentRepository();
        }
        public IActionResult Index([FromServices] IDepartmentRepository deptrepo)
        {
            //return View("Index", context.Students.ToList());
            return View("Index", studentRepository.GetAll());
        }
        [HttpGet]
        public IActionResult Add()
        {
            var std = new StdWithDeptListModelView()
            {
                //Departments = context.Departments.ToList()
                Departments = departmentRepository.GetAll()
            };
            return View("Add", std);
        }
        [HttpPost]
        public IActionResult SaveAdd(StdWithDeptListModelView std)
        {
            if (ModelState.IsValid)
            {

                //context.Students.Add(new Student()
                //{
                //    Name = std.Name,
                //    Grade = std.Grade,
                //    DepartmentId = std.DepartmentId,
                //    Department = context.Departments.FirstOrDefault(d => d.Id == std.DepartmentId)
                //});
                //context.SaveChanges();
                studentRepository.Add(new Student()
                {
                    Name = std.Name,
                    Grade = std.Grade,
                    DepartmentId = std.DepartmentId,
                });
                    //Department = departmentRepository.GetById(std.DepartmentId)
                studentRepository.Save();
                return RedirectToAction("Index");
            }
            std.Departments = departmentRepository.GetAll(); //context.Departments.ToList();
            return View("Add", std);
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            //var student = context.Students.FirstOrDefault(d => d.Id == id);
            var student = studentRepository.GetById(id);

            if (student == null)
            {
                return RedirectToAction("Index");
            }

            var std = new StdWithDeptListModelView()
            {
                Id = id,
                Name = student.Name,
                Grade = student.Grade,
                DepartmentId = student.DepartmentId,
                //Departments = context.Departments.ToList()
                Departments = departmentRepository.GetAll()
            };

            return View("Edit", std);
        }
        [HttpPost]
        public IActionResult SaveEdit(StdWithDeptListModelView std,int id)
        {
            if (ModelState.IsValid)
            {
                var student = studentRepository.GetById(id); //context.Students.FirstOrDefault(s => s.Id == id);

                if (student == null)
                {
                    return RedirectToAction("Index");
                }
                student.Name = std.Name;
                student.Grade = std.Grade;
                student.DepartmentId = std.DepartmentId;
                //context.SaveChanges();
                studentRepository.Save();
                return RedirectToAction("Index");
            }
            return View("Edit", std);
        }


    }
}
