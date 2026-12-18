using _2509B1.Models;

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace _2509B1.Controllers
{
    public class AuthController : Controller
    {


        //dependency injection
        private readonly _2509b1EcommerceContext db;

        public AuthController(_2509b1EcommerceContext _db)
        {
            this.db = _db;
        }
        public IActionResult Signup()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Signup(User user)
        {

            var checkUser = db.Users.FirstOrDefault(u => u.Email == user.Email);
            if (checkUser != null)
            {
                ViewBag.msg = "Account already exist";
                return RedirectToAction("Login");

            }
            else
            {
                var hasher = new PasswordHasher<string>();

                string hashPassword = hasher.HashPassword(user.Email, user.Password);
                user.Password = hashPassword;
                db.Users.Add(user);
                db.SaveChanges();
                ViewBag.msg = "Signup Successful!";
                return RedirectToAction("Login");
            }

           
        }
        public IActionResult Login()
        {
            return View();
        }
    }
}
