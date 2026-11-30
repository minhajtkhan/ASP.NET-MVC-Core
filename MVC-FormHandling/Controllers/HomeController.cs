using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MVC_FormHandling.Models;

namespace MVC_FormHandling.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public IActionResult SubmitRegistration(string name, string email)
        {
            ViewBag.Name = name;
            ViewBag.Email = email;

            return View("RegistrationSuccess");
        }

        [HttpGet]
        public IActionResult StudentForm()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SaveStudent(IFormCollection form)
        {
            string name = form["studentName"];
            string age = form["age"];
            string course = form["course"];

            ViewBag.Name = name;
            ViewBag.Age = age;
            ViewBag.Course = course;

            return View("StudentDetails");
        }

        public IActionResult SetSession()
        {
            HttpContext.Session.SetString(
                "Username",
                "Minhaj"
            );

            HttpContext.Session.SetInt32(
                "UserAge",
                25
            );

            return Content("Session Created Successfully!");
        }

        public IActionResult GetSession()
        {
            string name = HttpContext.Session.GetString("Username");

            int? age = HttpContext.Session.GetInt32("UserAge");

            return Content(
                $"Username: {name}, Age: {age}"
            );
        }

        public IActionResult RemoveSession()
        {
            HttpContext.Session.Remove("Username");

            return Content("Session Removed!");
        }

        public IActionResult ClearSession()
        {
            HttpContext.Session.Clear();

            return Content("All Session Data Cleared!");
        }

        public IActionResult SetCookie()
        {
            CookieOptions options = new CookieOptions();

            options.Expires = DateTime.Now.AddDays(7);
            options.HttpOnly = true;
            options.Secure = true;
            options.IsEssential = true;

            Response.Cookies.Append(
                "Username",
                "Minhaj",
                options
            );

            return Content("Cookie Created Successfully!");
        }

        public IActionResult GetCookie()
        {
            string username = Request.Cookies["Username"];

            return Content("Username: " + username);
        }

        public IActionResult DeleteCookie()
        {
            Response.Cookies.Delete("Username");

            return Content("Cookie Deleted!");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
