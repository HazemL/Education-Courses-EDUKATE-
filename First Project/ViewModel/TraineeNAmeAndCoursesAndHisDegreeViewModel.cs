using First_Project.Models;


namespace First_Project.ViewModel
{
    public class TraineeNAmeAndCoursesAndHisDegreeViewModel 
    {
        public string TraineeName {  get; set; }
        public string CourseNAme { get; set; }
        public int CourseDegree { get; set; }
        public string Stautas { get; set; }

        public List<Course> coursesList { get; set; }
        public Trainee trainee { get; set; }

    }
}
