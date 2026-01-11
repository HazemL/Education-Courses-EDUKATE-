using First_Project.Models;
using First_Project.Repository;
using First_Project.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace First_Project.Controllers
{
    public class CourseController : Controller
    {
        //Context context=new Context();
        ICourseRepository repository;
        IDepartmentRepository departmentRepository;
        public CourseController(ICourseRepository _courseRepo,IDepartmentRepository _depRepo)
        {
            repository = _courseRepo;  //new CourseRepository();
            departmentRepository = _depRepo;  //new DepartmentRepository();
        }
        //public List<Course> GetAllCourse()
        //{
        //    return repository.GetAll();
        //}

        //public Course GetCourseById(int id)
        //{
        //    return repository.GetById(id);
        //}

        public IActionResult ShowAll()
        {
            List<Course> course = repository.GetAll();
            List<Course> courseListModel =repository. GetAll();

            return View("ShowAll", course);
        }

   

        public IActionResult Details(int id)
        {
            Course course = repository.GetById(id);

            Course courseListModel = repository.GetById(id);
            return View("Details", courseListModel);


        }

        public IActionResult Add()
        {

            CoursewithInstructorandDepartmentViewModel cvm = new();
            var dep = departmentRepository.GetAll();
            


          
            cvm.departmentsList = dep;




            return View("Add", cvm);



        }
        public IActionResult SaveAdd(CoursewithInstructorandDepartmentViewModel NewCourseFromRequest)
        {
            if (ModelState.IsValid)
            {
                Course course = new Course()
                {
                    Name = NewCourseFromRequest.Name,
                    Degree = NewCourseFromRequest.Degree,
                    Mindegree = NewCourseFromRequest.Mindegree,
                    Hours = NewCourseFromRequest.Hours,
                    DepartmentID = NewCourseFromRequest.DepartmentID,
                

                };

                repository.Insert(course);
          

                return RedirectToAction("ShowAll");

            }
            var dep = departmentRepository.GetAll();

            NewCourseFromRequest.departmentsList = dep;

            //NewCourseFromRequest.departmentsList = context.Departments.ToList();



            return View("Add", NewCourseFromRequest);



        }
        [HttpGet]
        public IActionResult Search(string name)
        {
            //List<Course> courses = context.Courses
            //        .Include(c => c.Department)
            //        .Where(c => c.Name.Contains(name))
            //        .ToList();

            List<Course> courses =repository.GetAll().Where(c => c.Name.Contains(name))
                                     .ToList();

            ViewBag.SearchText = name;
            return View("Search", courses);
        }

        public IActionResult CheckHours(int Hours)
        {
            if (Hours % 3 == 0)
            {
                return Json(true);
            }
            return Json(false);
        }

        [HttpGet]
        public IActionResult CheckMinDegree(int Mindegree, int Degree)
        {
            if (Mindegree >= Degree)
                return Json(false);
            return Json(true);
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            Course course = repository.GetById(id);
            if (course == null)
            {
                return NotFound();
            }
            return View(course);
        }
        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            Course course = repository.GetById(id);
            if (course == null) { return NotFound(); }
            repository.Delete(id);
         
            return RedirectToAction("ShowAll");



        }
        
        //public IActionResult Edit(int id)
        //{

        //    Course courseModel =repository.GetById(id);
        //    List<Department> DeptList = departmentRepository.GetAll();
      
        //    CoursewithInstructorandDepartmentViewModel courseVM = new();

        //    courseVM.Id = courseModel.Id;
        //    courseVM.Name = courseModel.Name;
        //    courseVM.Degree = courseModel.Degree;
        //    courseVM.Mindegree = courseModel.Mindegree;
        //    courseVM.Hours = courseModel.Hours;
        //    courseVM.DepartmentID = courseModel.DepartmentID;

        //    courseVM.departmentsList = DeptList;
       
        //    return View("Edit", courseVM);
        //}
        public IActionResult Edit(int id)
        {
            // 1️⃣ جلب الكورس المطلوب من الـ Repository
            Course courseModel = repository.GetById(id);

            // 2️⃣ تحقق إن الكورس موجود فعلاً
            if (courseModel == null)
            {
                // ممكن تعيد توجيه المستخدم لقائمة الكورسات أو تعرض رسالة خطأ بسيطة
                return RedirectToAction("Index");
                // أو: return NotFound();
            }

            // 3️⃣ جلب الأقسام
            List<Department> DeptList = departmentRepository.GetAll();

            // 4️⃣ تجهيز الـ ViewModel
            CoursewithInstructorandDepartmentViewModel courseVM = new()
            {
                Id = courseModel.Id,
                Name = courseModel.Name,
                Degree = courseModel.Degree,
                Mindegree = courseModel.Mindegree,
                Hours = courseModel.Hours,
                DepartmentID = courseModel.DepartmentID,
                departmentsList = DeptList
            };

            
            return View("Edit", courseVM);
        }

        [HttpPost]
        public IActionResult SaveEdit(CoursewithInstructorandDepartmentViewModel courseFRomREq)
        {
            if (courseFRomREq.Name != null)
            { 
             
                Course courseFromDB = new Course();//context.Employees.FirstOrDefault(e => e.Id == EmpFRomREq.Id);
          
                courseFromDB.Id = courseFRomREq.Id;
                courseFromDB.Name = courseFRomREq.Name;
                courseFromDB.Degree = courseFRomREq.Degree;
                courseFromDB.Mindegree = courseFRomREq.Mindegree;
                
                courseFromDB.Hours = courseFRomREq.Hours;
                courseFromDB.DepartmentID = courseFRomREq.DepartmentID;
                repository.Edit(courseFromDB);
             
        
     
                return RedirectToAction("ShowAll", "Course");
            }

            courseFRomREq.departmentsList = departmentRepository.GetAll();
            return View("Edit", courseFRomREq);
        }

        public IActionResult SetSession(string name)
        {
           
            HttpContext.Session.SetString("Name", name);
       
            return Content("Session Save");
        }
    
        public IActionResult GetSession()
        {
            string name = HttpContext.Session.GetString("Name");
         

            return Content($"name={name}");
        }
        public IActionResult CoursesSection()
        {
            var courses = repository.GetAll(); // دي بتجيب الكورسات من قاعدة البيانات
            return PartialView("_CoursesPartial", courses);
        }




    }
}
