using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Demo.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }
        [Required, MinLength(3, ErrorMessage = "Name Must Be More Than 2 Letters"), MaxLength(25, ErrorMessage = "Name Must Be Less Than 25 Letters")]
        public string Name { get; set; }
        [Required, Range(20000, 50000)]
        public int Salary { get; set; }
        [Required]
        public string JobTitle { get; set; }
        [Required, RegularExpression(@"\w+\.(jpg|png)",ErrorMessage ="Image Must Be jpg or png")]
        public string ImageUrl { get; set; }
        [Required, RegularExpression("(Alex|Cairo)",ErrorMessage ="Address Must Be Alex or Cairo")]
        public string? Address { get; set; }
        [ForeignKey("Department")]
        public int DepartmentId { get; set; }
        public Department? Department { get; set; }
    }
}
