using Demo.Models;

namespace Demo.Repositories
{
    public interface IDepartmentRepository
    {
        void Add(Department department);

        void Update(Department department);

        void Delete(int id);

        Department GetById(int id);

        List<Department> GetAll();
        public void Save();

    }
}
