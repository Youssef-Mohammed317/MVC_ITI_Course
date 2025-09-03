using System.ComponentModel.DataAnnotations;

namespace Demo.ViewModel
{
    public class RegisterUserViewModel
    {
        [Required(ErrorMessage = "*")] // change error message
        public string UserName { get; set; }
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Compare("Password")]
        [DataType(DataType.Password)]
        [Display(Name = "Password Confirm")]
        public string Confirm_Password { get; set; }

        public string Address { get; set; }

    }
}
