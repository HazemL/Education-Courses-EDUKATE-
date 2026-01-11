using First_Project.Models;
using First_Project.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace First_Project.Controllers
{
    public class creResultController : Controller
    {
        Context context = new Context();

        [HttpGet]
        [Route("trainee/{Tid:int}/{Cid:int}", Name = "ResultVm")]
        public IActionResult ResultVm(int Tid, int Cid)
        {
            creResult creResultModel = context.creResults
                .Include(r => r.Trainee)
                 .Include(r => r.Course)
                 .FirstOrDefault(r => r.TraineeID == Tid && r.CourseID == Cid);

            Course courseModel = context.Courses.FirstOrDefault(c => c.Id == Cid);
            TraineeNAmeAndCoursesAndHisDegreeViewModel traineeVm =
                new TraineeNAmeAndCoursesAndHisDegreeViewModel();
            traineeVm.TraineeName = creResultModel.Trainee.Name;
            traineeVm.CourseNAme = creResultModel.Course.Name;
            traineeVm.CourseDegree = creResultModel.Degree;
            traineeVm.Stautas = (creResultModel.Degree >= Convert.ToInt32(creResultModel.Course.Mindegree)) ? "Pass" : "Fail";
            return View("ResultVm",traineeVm);



        }

        public IActionResult ShowTraineeByCourseId(int id)
        {
            List<Course> traineesInCourse = context.creResults
               .Include(r => r.Trainee)
                .Where(r => r.CourseID==id)
                .Select( r=>new Course
                {
                    Id = r.Trainee.Id,
                    Name = r.Trainee.Name,
                    Degree=r.Degree
                }
                ).ToList();

            Course course = context.Courses.FirstOrDefault(c => c.Id == id);
            TraineeNAmeAndCoursesAndHisDegreeViewModel traineeVm =
               new TraineeNAmeAndCoursesAndHisDegreeViewModel();

            
            traineeVm.CourseNAme = course.Name;
            traineeVm.coursesList = traineesInCourse;

            return View("ShowTraineeByCourseId", traineeVm);


        }

   
    }
}
