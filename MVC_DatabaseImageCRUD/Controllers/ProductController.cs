using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MVC_DatabaseImageCRUD.Models;

namespace MVC_DatabaseImageCRUD.Controllers
{
    public class ProductController : Controller
    {
        private readonly AspnetmvccoreContext db;
        private readonly IWebHostEnvironment env;

        public ProductController(AspnetmvccoreContext db, IWebHostEnvironment env)
        {
            this.db = db;
            this.env = env;
        }
        public IActionResult Index()
        {
            List<Product> products = db.Products.Include(p => p.Category).ToList();
            return View(products);
        }
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Categories = new SelectList(db.Categories.ToList(), "CategoryId", "CategoryName");
            return View();
        }
        [HttpPost]
        public IActionResult Create(Product p, IFormFile ImageFile)
        {
            string fileName = Path.GetFileName(ImageFile.FileName);
            string folder = Path.Combine(env.WebRootPath, "images");
            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

            string path = Path.Combine(folder, fileName);
            using (var stream = new FileStream(path, FileMode.Create))
            {
                ImageFile.CopyTo(stream);
            }

            p.ProductImage = "/images/" + fileName;
            db.Products.Add(p);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var product = db.Products.Find(id);

            if (product == null)
            {
                return NotFound();
            }

            ViewBag.Categories = new SelectList(db.Categories.ToList(), "CategoryId", "CategoryName", product.CategoryId);

            return View(product);
        }
        [HttpPost]
        public IActionResult Edit(Product p, IFormFile? ImageFile)
        {
            if (ImageFile != null)
            {
                string fileName = Path.GetFileName(ImageFile.FileName);
                string path = Path.Combine(env.WebRootPath, "images", fileName);
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    ImageFile.CopyTo(stream);
                }
                p.ProductImage = "/images/" + fileName;
            }

            db.Entry(p).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {
            var p = db.Products.Find(id);
            db.Products.Remove(p);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
