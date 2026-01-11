using First_Project.Models;
using First_Project.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace First_Project.Controllers
{
    public class TraineeController : Controller
    {
        Context context= new Context();
        public IActionResult ShowTraineeCourseById(int id)
        {
            List<Course> traineesCourse = context.creResults
               .Include(r => r.Course)
                .Where(r => r.TraineeID == id)
                .Select(r => new Course
                {
                    Id = r.Course.Id,
                    Name = r.Course.Name,
                    Degree = r.Degree

                }
                ).ToList();

            Trainee trainee = context.Trainees.FirstOrDefault(t => t.Id == id);
            TraineeNAmeAndCoursesAndHisDegreeViewModel traineeVm =
               new TraineeNAmeAndCoursesAndHisDegreeViewModel();


            traineeVm.TraineeName = trainee.Name;
            traineeVm.coursesList =traineesCourse;

            return View("ShowTraineeCourseById", traineeVm);


        }
    }
}
