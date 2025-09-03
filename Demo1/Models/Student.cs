using Demo.Models.CustomAttribute;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Demo.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }
        [Required,MaxLength(25),MinLength(3),
            UniqueStudentName(msg = "This Name is Exist")
            ]
        public string Name { get; set; }
        [Range(0,100)]
        public int Grade { get; set; }
        [ForeignKey(nameof(Department))]
        public int DepartmentId { get; set; }

        public virtual Department? Department { get; set; }
    }
}
