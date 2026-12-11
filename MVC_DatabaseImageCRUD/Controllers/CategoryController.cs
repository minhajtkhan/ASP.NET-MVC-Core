using Microsoft.AspNetCore.Mvc;
using MVC_DatabaseImageCRUD.Models;
using Microsoft.EntityFrameworkCore;

namespace MVC_DatabaseCRUD.Controllers
{
    public class CategoryController : Controller
    {
        private readonly AspnetmvccoreContext db;

        public CategoryController(AspnetmvccoreContext db)
        {
            this.db = db;
        }
        public IActionResult Index()
        {
            var categories = db.Categories.ToList();
            return View(categories);
        }
        public IActionResult Delete(int Id)
        {
            var cat = db.Categories.Find(Id);
            if (cat == null)
            {
                return NotFound();
            }
            db.Categories.Remove(cat);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Edit(int Id)
        {
            var cat = db.Categories.Find(Id);
            if (cat == null)
            {
                return NotFound();
            }
            return View(cat);
        }
        [HttpPost, ActionName("Edit")]
        public IActionResult EditCategory(Category category)
        {
            if (ModelState.IsValid)
            {
                db.Entry(category).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(category);
        }
        [HttpGet]
        public IActionResult AddCategory()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddCategory(Category category)
        {
            if (ModelState.IsValid)
            {
                db.Categories.Add(category);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View();
        }
    }
}
