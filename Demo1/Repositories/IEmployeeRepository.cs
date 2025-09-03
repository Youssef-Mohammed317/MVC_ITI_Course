using Demo.Models;

namespace Demo.Repositories
{
    public interface IEmployeeRepository
    {
        void Add(Employee employee);

        void Update(Employee employee);

        void Delete(int id);

        Employee GetById(int id);

        List<Employee> GetAll();

        Employee GetByIdWithDepartment(int id);

        List<Employee> GetByDepartmentId(int id);

        void Save();
    }
}
