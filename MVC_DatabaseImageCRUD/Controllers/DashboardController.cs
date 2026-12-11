using Microsoft.AspNetCore.Mvc;
using MVC_DatabaseImageCRUD.Models;

namespace MVC_DatabaseCRUD.Controllers
{
    public class DashboardController : Controller
    {
        private readonly AspnetmvccoreContext db;

        public DashboardController(AspnetmvccoreContext db)
        {
            this.db = db;
        }

        public IActionResult AdminDashboard()
        {
            var role = HttpContext.Session.GetString("Role");

            if (string.IsNullOrEmpty(role))
                return RedirectToAction("Login", "Auth");

            if (role != "Admin")
                return RedirectToAction("UserDashboard"); // block non-admins

            ViewBag.TotalUsers = db.Users.Count();
            return View();
        }

        public IActionResult UserDashboard()
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("Login", "Auth");

            var user = db.Users.Find(userId);
            return View(user);
        }
    }
}
