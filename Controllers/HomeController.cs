using Microsoft.AspNetCore.Mvc;
using System.Linq;
using ClinicSystem.Models;
using ClinicSystem.Data;

namespace ClinicSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string search)
        {
            var doctors = _context.Doctors.ToList();

            if (!string.IsNullOrEmpty(search))
            {
                doctors = doctors.Where(d =>
                    d.Name.Contains(search) ||
                    d.Specialty.Contains(search))
                    .ToList();
            }

            return View(doctors);
        }

        public IActionResult Details(string name)
        {
            var doctor = _context.Doctors
                .FirstOrDefault(d => d.Name == name);

            if (doctor == null)
            {
                return RedirectToAction("Index");
            }

            return View(doctor);
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}