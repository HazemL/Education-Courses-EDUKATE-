using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace First_Project.ViewModel
{
    public class CoursewithInstructorandDepartmentViewModel
    {
       
        public int Id { get; set; }
        [Required(ErrorMessage = "Course name is required")]
        [MinLength(3, ErrorMessage = "course name must be at least 3 characters")]
        [Unique]
        public string Name { get; set; }
        [Range(50,100,ErrorMessage ="Degree must be betweeen 50and 100")]
        public int Degree { get; set; }
        [Required(ErrorMessage = "MinDegree name is required")]
        [Remote("CheckMinDegree", "Course", ErrorMessage ="MinDegree in valid",AdditionalFields ="Degree")]
        public int Mindegree { get; set; }
        [Required(ErrorMessage = "select department is required")]
        public int DepartmentID { get; set; }
        [Required]
        [Houres]
        public int Hours { get; set; }

     

        public List<Department>? departmentsList { get; set; }

  
    }
}
