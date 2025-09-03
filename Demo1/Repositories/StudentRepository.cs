using Demo.Models;

namespace Demo.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        ITIContext context;
        public StudentRepository(ITIContext _context)
        {
            context = _context;// new ITIContext();
        }
        public void Add(Student student)
        {
            context.Students.Add(student);
        }

        public void Delete(int id)
        {
            context.Remove(GetById(id));
        }

        public List<Student> GetAll()
        {
            return context.Students.ToList();
        }

        public Student GetById(int id)
        {
            return context.Students.FirstOrDefault(s => s.Id == id);
        }

        public void Save()
        {
            context.SaveChanges();
        }

        public void Update(Student student)
        {
            context.Update(student);
        }
    }
}
