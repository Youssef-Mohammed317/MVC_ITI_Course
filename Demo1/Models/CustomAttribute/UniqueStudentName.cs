using System.ComponentModel.DataAnnotations;

namespace Demo.Models.CustomAttribute
{
    public class UniqueStudentNameAttribute : ValidationAttribute
    {
        public string msg { get; set; } = string.Empty;
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var context = new ITIContext();

            string str = value?.ToString() ?? "";

            var std = context.Students.FirstOrDefault(s => s.Name == str);

            if (std != null)
                return new ValidationResult(msg);
            return ValidationResult.Success;
        }
    }
}
