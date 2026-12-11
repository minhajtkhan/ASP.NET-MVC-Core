using Microsoft.AspNetCore.Mvc;

namespace MVC_DatabaseImageCRUD.Controllers
{
    // View-only controllers for the storefront pages copied from MVC_DatabaseCRUD.
    // They only render the static views so the navbar / footer links work.

    public class ShopController : Controller
    {
        public IActionResult Index() => View();
        public IActionResult PlayStation() => View();
        public IActionResult Xbox() => View();
        public IActionResult Accessories() => View();
        public IActionResult Details(int? id) => View();
    }

    public class OffersController : Controller
    {
        public IActionResult Index() => View();
    }

    public class CartController : Controller
    {
        public IActionResult Index() => View();
    }

    public class CheckoutController : Controller
    {
        public IActionResult Index() => View();
    }

    public class InfoController : Controller
    {
        public IActionResult About() => View();
        public IActionResult Contact() => View();
        public IActionResult Faq() => View();
        public IActionResult Privacy() => View();
        public IActionResult Returns() => View();
        public IActionResult Shipping() => View();
        public IActionResult Terms() => View();
    }
}
