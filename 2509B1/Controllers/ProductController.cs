
using _2509B1.Models;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace _2509B1.Controllers
{
    public class ProductController : Controller
    {
        //dependency injection
        private readonly _2509b1EcommerceContext db;

        public ProductController(_2509b1EcommerceContext _db)
        {
            this.db = _db;
        }

        public IActionResult Index()
        {
            var products = db.Products;

            return View(products);
        }

        public IActionResult Create()
        {

            ViewBag.CatId = new SelectList(db.Categories, "CatId", "CatName");

            return View();
        }

        //[HttpPost]
        //public IActionResult Create(Product product)
        //{
        //    db.Products.Add(product);
        //    db.SaveChanges();
        //    return RedirectToAction("Index");
        //}



        [HttpPost]
        public IActionResult AddProductWithImage(Product product,IFormFile file)
        {

            string imagename = DateTime.Now.ToString("yymmddhhmmss");//2410152541245412                                                 
            imagename += "-" + Path.GetFileName(file.FileName);//2410152541245412-sonata.jpg
            var imagepath = Path.Combine(HttpContext.Request.PathBase.Value, "wwwroot/Uploads");
            var imageValue = Path.Combine(imagepath, imagename);
            using (var stream = new FileStream(imageValue, FileMode.Create))
            {
                file.CopyTo(stream);
            }
            product.Image = Path.Combine("/Uploads", imagename); ;
            db.Products.Add(product);
            db.SaveChanges();
            return RedirectToAction("Index");


        }






        public IActionResult Details(int id)
        {
            var product = db.Products.Find(id);

            return View(product);
        }
     
        
        public IActionResult Delete(int id)
        {
            var product = db.Products.Find(id);

            return View(product);
        }

        [HttpPost]
        public IActionResult Delete(Product product)
        {
            db.Products.Remove(product);
            db.SaveChanges();

            return RedirectToAction("Index");
        }


        public IActionResult Edit(int id)
        {
            ViewBag.CatId = new SelectList(db.Categories, "CatId", "CatName");
            var product = db.Products.Find(id);

            return View(product);
        }


        [HttpPost]
        public IActionResult Edit(Product product)
        {
            db.Products.Update(product);
            db.SaveChanges();

            return RedirectToAction("Index");
        }


        //[HttpPost]

        //public IActionResult AddProductWithImage(Product item, IFormFile file)
        //{

        //    string imagename = DateTime.Now.ToString("yymmddhhmmss");//2410152541245412
        //    imagename += "-" + Path.GetFileName(file.FileName);//2410152541245412-sonata.jpg
        //    var imagepath = Path.Combine(HttpContext.Request.PathBase.Value, "wwwroot/uploads");

        //    var imageValue = Path.Combine(imagepath, imagename);

        //    using (var stream = new FileStream(imageValue, FileMode.Create))
        //    {
        //        file.CopyTo(stream);
        //    }

        //    var dbimage = Path.Combine("/uploads", imagename);//Uploads/2410152541245412-sonata.jpg

        //    item.Image = dbimage;

        //    db.Products.Add(item);
        //    db.SaveChanges();
        //    ViewBag.CatId = new SelectList(db.Categories, "CatId", "CatName");
        //    return RedirectToAction("Index");

        //}










    }
}
