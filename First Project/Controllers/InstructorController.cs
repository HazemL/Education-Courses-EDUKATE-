using First_Project.Models;
using First_Project.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace First_Project.Controllers
{
    public class InstructorController : Controller
    {
        Context context= new Context();
        public IActionResult ShowAll()
        {
            InstructorBL instructorBL = new InstructorBL();
            List<Instructor> instructorsListModel = instructorBL.GetAllInstructors();

            return View("ShowAll", instructorsListModel);
        }

        public IActionResult Details(int id) {

            InstructorBL instructorBL = new InstructorBL();
            Instructor instructorsListModel = instructorBL.GetInstructorsById(id);
            return View("Details", instructorsListModel);


        }

        [HttpGet]
        public IActionResult Add()
        {

            InstructorWithDepartmentesAndCoursesViewModel ivm = new();
            var dep = context.Departments.ToList();
            var crs = context.Courses.ToList();

            //ivm.Id = instructorModel.Id;
            //ivm.Name = instructorModel.Name;
            //ivm.Image = instructorModel.Image;
            //ivm.Salary = instructorModel.Salary;
            //ivm.Address = instructorModel.Address;
            //ivm.CourseID = instructorModel.CourseID;
            //ivm.DepartmentID = instructorModel.DepartmentID;
            ivm.CoursesList = crs;
            ivm.departmentsList = dep;




            return View("Add",ivm);
          

           
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveAdd(InstructorWithDepartmentesAndCoursesViewModel model)
        {
            Console.WriteLine("🎯 SaveAdd called!");

            if (!ModelState.IsValid)
            {
                Console.WriteLine("❌ ModelState invalid");
                foreach (var error in ModelState)
                {
                    Console.WriteLine($"🔸 {error.Key} => {string.Join(", ", error.Value.Errors.Select(e => e.ErrorMessage))}");
                }

                // عشان نرجع القايمتين تاني للفيو
                model.departmentsList = context.Departments.ToList();
                model.CoursesList = context.Courses.ToList();
                return View("Add", model);
            }

            Console.WriteLine("✅ ModelState is valid");

            string fileName = "default.png";
            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                fileName = Path.GetFileName(model.ImageFile.FileName);
                string uploadDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
                if (!Directory.Exists(uploadDir)) Directory.CreateDirectory(uploadDir);
                string filePath = Path.Combine(uploadDir, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    model.ImageFile.CopyTo(stream);
                }
            }

            var instructor = new Instructor()
            {
                Name = model.Name,
                Address = model.Address,
                Salary = model.Salary,
                DepartmentID = model.DepartmentID,
                CourseID = model.CourseID,
                Image = fileName
            };

            context.Instructors.Add(instructor);
            context.SaveChanges();

            Console.WriteLine("✅ Instructor saved successfully!");
            return RedirectToAction("ShowAll");
        }



        [HttpGet]
        public JsonResult GetCoursesByDepartmentId(int departmentId)
        {
            var courses = context.Courses
                .Where(c => c.DepartmentID == departmentId)
                .Select(c => new { c.Id, c.Name })
                .ToList();

            return Json(courses);
        }








    }
}
