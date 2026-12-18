using System.Diagnostics;

using _2509B1.Models;

using Microsoft.AspNetCore.Mvc;

namespace _2509B1.Controllers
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

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult About()
        {
            TempData.Keep();
            return View();
        }

        public IActionResult Contact()
        {
            //Data passing to views 
            //ViewBag

            //ViewBag.email = "support@hn.com";
            ////ViewData
            //ViewData["name"] = "HN Corps";

            ////TempData (cross action)
            //TempData["number"]="+92 3241257793";
            //TempData.Keep();


            return View();
        }

        [HttpGet]
        public IActionResult AddDetails()
        {
            TempData.Keep();
            return View("Form");
        }

        [HttpPost]
        public IActionResult AddDetails(string email)
        {
            TempData["email"] = email;
            return RedirectToAction("AddDetails");
        }

        public IActionResult Admin()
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
