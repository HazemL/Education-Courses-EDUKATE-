
        using Microsoft.AspNetCore.Mvc;
using First_Project.Repository; // أو حسب مكان الريبو عندك

namespace First_Project.ViewComponents
    {
        public class CoursesViewComponent : ViewComponent
        {
            private readonly ICourseRepository _repository;

            // نعمل Inject للـ Repository عشان نقدر نجيب الداتا
            public CoursesViewComponent(ICourseRepository repository)
            {
                _repository = repository;
            }

            // هنا الميثود اللي هتتعامل مع الواجهة
            public IViewComponentResult Invoke()
            {
                var courses = _repository.GetAll(); // تجيب كل الكورسات من الداتا بيز
                return View(courses); // تبعتهم للـ View بتاع الكومبوننت
            }
        }
    }

