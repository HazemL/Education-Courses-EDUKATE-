using First_Project.ViewModel;
using System.ComponentModel.DataAnnotations;

namespace First_Project.Models
{
    public class UniqueAttribute:ValidationAttribute
    {
        protected override ValidationResult? IsValid
            (object? value, ValidationContext validationContext)
        {
            string name = value.ToString();

            CoursewithInstructorandDepartmentViewModel EmpFRmoReq = validationContext.ObjectInstance as CoursewithInstructorandDepartmentViewModel;


            Context context = new Context();
            Course EmpFromDB =
                context.Courses
                .FirstOrDefault(e => e.Name == name && e.DepartmentID == EmpFRmoReq.DepartmentID);
            if (EmpFromDB == null)
            {
                //sucess
                return ValidationResult.Success;
            }
            return new ValidationResult("Name Already Exist :(");
        }
    }
}
