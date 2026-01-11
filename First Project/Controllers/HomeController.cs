using First_Project.Models;
using First_Project.Repository;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace First_Project.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }
        //private readonly ICourseRepository _courseRepo;

        //public HomeController(ICourseRepository courseRepo)
        //{
        //    _courseRepo = courseRepo;
        //}
        public IActionResult Index()
        {
            //var courses = _courseRepo.GetAll(); // ?? ?? ??? DbContext ??????
            //ViewBag.Courses = courses;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult oddOrEven(int i)
        {
            if (i % 2 == 0)
            {
                return View("View1");
            }
            else
            {
                return Content("Hello Hazem ");
            }
        }

    }
}
