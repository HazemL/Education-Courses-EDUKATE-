using System.ComponentModel.DataAnnotations.Schema;

namespace First_Project.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Degree { get; set; }
        public int Mindegree { get; set; }
        [ForeignKey("Department")]
        public int DepartmentID { get; set; }
        public int Hours { get; set; }

        public virtual List<Instructor> Instructors { get; set; }

        public virtual Department Department { get; set; }

        public virtual List<creResult> CreResultses { get; set; }

    }
}
