using Demo.Models;
using Demo.Models.CustomAttribute;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Demo.ViewModel
{
    public class StdWithDeptListModelView
    {
        [Key]
        public int Id { get; set; }
        [Required, MaxLength(25), MinLength(3),
            //UniqueStudentName(msg = "This Name is Exist")
            ]
        public string Name { get; set; }
        [Range(0, 100)]
        public int Grade { get; set; }
        [ForeignKey(nameof(Department))]
        public int DepartmentId { get; set; }

        public List<Department>? Departments { get; set; }
    }
}
