using Demo.Models;
using Microsoft.EntityFrameworkCore;

namespace Demo.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        ITIContext context;
        public EmployeeRepository(ITIContext _context) {

            context = _context;// new ITIContext();
        }
        public void Add(Employee employee)
        {
            context.Add(employee);
        }

        public void Delete(int id)
        {
            context.Remove(GetById(id));
        }

        public List<Employee> GetAll()
        {
            return context.Employees.ToList();
        }

        public Employee GetById(int id)
        {
            return context.Employees.FirstOrDefault(e => e.Id == id);
        }

        public void Save()
        {
            context.SaveChanges();
        }

        public void Update(Employee employee)
        {
            context.Update(employee);
        }

        public Employee GetByIdWithDepartment(int id)
        {
            return context.Employees.Include(e => e.Department).FirstOrDefault(e => e.Id == id);
        }

        public List<Employee> GetByDepartmentId(int id)
        {
            return context.Employees.Where(e => e.DepartmentId == id).ToList();
        }
    }
}
