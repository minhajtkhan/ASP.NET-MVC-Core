using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MVC_Introduction_Fundamentals.Models;

namespace MVC_Introduction_Fundamentals.Controllers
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

        public IActionResult About()
        {
            return Content("This is About Page");
            //return View();
        }

        public IActionResult Contact()
        {
            return Content("This is Contact Page");
            //return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
