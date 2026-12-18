using _2509B1.Models;

using Microsoft.AspNetCore.Mvc;

namespace _2509B1.Controllers
{
    public class CategoryController : Controller
    {

        //dependency injection
        private readonly _2509b1EcommerceContext db;

        public CategoryController(_2509b1EcommerceContext _db)
        {
            this.db = _db;
        }

        public IActionResult Index()
        {
            var categories = db.Categories;
            return View(categories);
        }

        public IActionResult Add()
        {
       
            return View();
        }

        [HttpPost]
        public IActionResult Add(Category category)
        {

            db.Categories.Add(category);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
