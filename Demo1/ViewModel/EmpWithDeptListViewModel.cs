using Demo.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Demo.ViewModel
{
    public class EmpWithDeptListViewModel
    {
        public int Id { get; set; }
        //[Display(Name = "Full Name")]
        //[DataType(DataType.Password)]
        public string Name { get; set; }
        public int Salary { get; set; }
        public string JobTitle { get; set; }
        public string ImageUrl { get; set; }
        public string? Address { get; set; }
        [Display(Name="Department")]
        public int DepartmentId { get; set; }

        public List<Department>? Departments { get; set; }
    }
}
