using System.ComponentModel.DataAnnotations;

namespace Demo01.Models
{
    public class Department
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string? ManagerName { get; set; }
        public List<Employee>? Employees { get; set; }
    }
}
