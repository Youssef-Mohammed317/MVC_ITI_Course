using Demo.Models;

namespace Demo.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        ITIContext context;
        public DepartmentRepository(ITIContext _context)
        {
            context = _context; //new ITIContext();
        }
        public void Add(Department department)
        {
            context.Add(department);
        }

        public void Delete(int id)
        {

            context.Remove(GetById(id));
        }

        public List<Department> GetAll()
        {
            return context.Departments.ToList();
        }

        public Department GetById(int id)
        {
            return context.Departments.FirstOrDefault(d => d.Id == id);
        }

        public void Update(Department department)
        {
            context.Update(department);
        }

        public void Save()
        {
            context.SaveChanges();
        }
    }
}
