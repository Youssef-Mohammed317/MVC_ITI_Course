using System.ComponentModel.DataAnnotations;

namespace Demo.ViewModel
{
    public class RoleViewModel
    {
        [Required,Display(Name ="Role Name")]
        public string? RoleName { get; set; }
    }
}
