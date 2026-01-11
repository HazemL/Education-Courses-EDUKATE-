using System.ComponentModel.DataAnnotations.Schema;

namespace First_Project.Models
{
    public class creResult
    {
        public int  Id { get; set; }
        public int Degree { get; set; }
        [ForeignKey("Trainee")]
        public int TraineeID  { get; set; }
        [ForeignKey("Course")]
        public int CourseID { get; set; }

        public virtual Course Course { get; set; }

        public virtual Trainee Trainee { get; set; }
    }
}
