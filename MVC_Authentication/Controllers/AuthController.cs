using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MVC_Authentication.Models;

namespace MVC_Authentication.Controllers
{
    public class AuthController : Controller
    {
        private readonly AspnetmvccoreContext db;
        private readonly PasswordHasher<User> hasher = new PasswordHasher<User>();

        public AuthController(AspnetmvccoreContext db)
        {
            this.db = db;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(string Email,string Password)
        {
            // 1. Find the user by email
            var user = db.Users.FirstOrDefault(u => u.Email == Email);

            if (user != null)
            {
                // 2. PASSWORD VERIFICATION: compare entered password with stored hash
                var result = hasher.VerifyHashedPassword(user, user.PasswordHash, Password);

                if (result == PasswordVerificationResult.Success ||
                    result == PasswordVerificationResult.SuccessRehashNeeded)
                {
                    // 3. SESSION STORING: save user info on the server
                    HttpContext.Session.SetInt32("UserId", user.UserId);
                    HttpContext.Session.SetString("UserName", user.Username);
                    HttpContext.Session.SetString("Role", user.Role);

                    // 4. Role-based redirect
                    if (user.Role == "Admin")
                        return RedirectToAction("AdminDashboard", "Dashboard");

                    return RedirectToAction("UserDashboard", "Dashboard");
                }
            }

                return View();
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Register(User user)
        {
            user.Role = "Admin";
            ModelState.Remove("Role");
            if (ModelState.IsValid)
            {
                // 1. Check whether the email already exists
                if (db.Users.Any(u => u.Email == user.Email))
                {
                    ModelState.AddModelError("Email", "Email already registered");
                    return View(user);
                }
                user.PasswordHash = hasher.HashPassword(user, user.PasswordHash);
                db.Users.Add(user);
                db.SaveChanges();

                return RedirectToAction("Login");

            }
            return View(user);
        }

        public IActionResult Logout()
        {
            return View();
        }
    }
}
