using Demo.Models;

namespace Demo.Repositories
{
    public interface IStudentRepository
    {
        void Add(Student student);

        void Update(Student student);

        void Delete(int id);

        Student GetById(int id);

        List<Student> GetAll();
        public void Save();
    }
}
