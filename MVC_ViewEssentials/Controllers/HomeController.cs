using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MVC_ViewEssentials.Models;

namespace MVC_ViewEssentials.Controllers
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
            ViewBag.Name = "Ali";
            ViewBag.Age = 22;
            ViewBag.Course = "ASP.NET Core MVC";
            return View();
        }
        public IActionResult About()
        {
            ViewData["Name"] = "Ahmed";
            ViewData["Age"] = 25;
            ViewData["Department"] = "Software Engineering";

            return View();
        }
        public IActionResult Save()
        {
            TempData["Message"] = "Student record saved successfully!";

            return RedirectToAction("Result");
        }

        public IActionResult Result()
        {
            return View();
        }

        public IActionResult RazorDemo()
        {
            ViewBag.Name = "Ali";
            ViewBag.Age = 20;
            string[] students =
            {
                "Ali",
                "Ahmed",
                "Sara",
                "John",
                "Ayesha"
            };

            ViewBag.Students = students;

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
    }
}
