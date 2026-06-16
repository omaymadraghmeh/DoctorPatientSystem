using ClinicSystem.Data;
using ClinicSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace ClinicSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(string name, string email, string password)
        {
            var user = new User
            {
                FullName = name,
                Email = email,
                Password = password,
                Role = (email == "admin@test.com") ? "Admin" : "Patient"
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            HttpContext.Session.SetString("UserName", user.FullName);
            HttpContext.Session.SetString("Role", user.Role);

            if (user.Role == "Admin")
            {
                return RedirectToAction("Dashboard", "Admin");
            }

            return RedirectToAction("Index", "Home");
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var user = _context.Users
                .FirstOrDefault(u => u.Email == email &&
                                     u.Password == password);

            if (user == null)
            {
                ViewBag.Error = "البريد الإلكتروني أو كلمة المرور غير صحيحة";
                return View();
            }

            HttpContext.Session.SetString("UserName", user.FullName);
            HttpContext.Session.SetString("Role", user.Role);

            if (user.Role == "Admin")
            {
                return RedirectToAction("Dashboard", "Admin");
            }

            return RedirectToAction("Index", "Home");
        }

        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ChangePassword(string email, string oldPassword, string newPassword)
        {
            var user = _context.Users
                .FirstOrDefault(u => u.Email == email &&
                                     u.Password == oldPassword);

            if (user == null)
            {
                ViewBag.Error = "البريد الإلكتروني أو كلمة المرور القديمة غير صحيحة";
                return View();
            }

            user.Password = newPassword;
            _context.SaveChanges();

            ViewBag.Success = "تم تغيير كلمة المرور بنجاح";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}