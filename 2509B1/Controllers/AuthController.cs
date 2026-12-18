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

        [HttpGet] // to display signup form
        public IActionResult Signup()
        {
            return View();
        }

        [HttpPost] // to process form data and add user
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

        [HttpGet] // to display login form

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost] // to process form data and authenticate use
        public IActionResult Login(User user)
        {
            var checkUser = db.Users.FirstOrDefault(u => u.Email == user.Email);
            if (checkUser == null)
            {
                ViewBag.msg = "Account does not exist";
                return RedirectToAction("Signup");
            }
            else
            {
                var hasher = new PasswordHasher<string>();
                //                                           haris@gmail.com     djfjdfhdjh334343423434#$#$ , 123
                var checkPassword = hasher.VerifyHashedPassword(user.Email, checkUser.Password  ,user.Password);
                if (checkPassword == PasswordVerificationResult.Success)
                {
                    ViewBag.msg = "Login Success";
                    return RedirectToAction("Index","Home");
                }
                else
                {
                    ViewBag.msg = "Invalid Credentials";
                    return View();
                }

            }
        }
    }
}
