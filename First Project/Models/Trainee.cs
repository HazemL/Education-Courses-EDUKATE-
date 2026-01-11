using System.ComponentModel.DataAnnotations.Schema;

namespace First_Project.Models
{
    public class Trainee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Image { get; set; }
        public int Grade { get; set; }
        public string Address { get; set; }
        [ForeignKey("Department")]
        public int DepartmentID { get; set; }

        public virtual List<creResult> creResultses { get; set; }

        public virtual Department Department { get; set; }
    }
}
