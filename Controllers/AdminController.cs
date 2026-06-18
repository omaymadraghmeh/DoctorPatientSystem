using ClinicSystem.Data;
using ClinicSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace ClinicSystem.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("Role") == "Admin";
        }

        public IActionResult Dashboard()
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Users = _context.Users.ToList();
            ViewBag.Doctors = _context.Doctors.ToList();

            ViewBag.UserCount = _context.Users.Count();
            ViewBag.DoctorCount = _context.Doctors.Count();
            ViewBag.AppointmentCount = _context.Appointments.Count();

            var appointments = _context.Appointments.ToList();

            return View(appointments);
        }

        public IActionResult Approve(int id)
        {
            var appointment = _context.Appointments.Find(id);

            if (appointment != null)
            {
                appointment.Status = "Approved";
                _context.SaveChanges();
            }

            return RedirectToAction("Dashboard");
        }

        public IActionResult Reject(int id)
        {
            var appointment = _context.Appointments.Find(id);

            if (appointment != null)
            {
                appointment.Status = "Rejected";
                _context.SaveChanges();
            }

            return RedirectToAction("Dashboard");
        }

        public IActionResult EditAppointment(int id)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Index", "Home");
            }

            var appointment = _context.Appointments.Find(id);

            if (appointment == null)
            {
                return RedirectToAction("Dashboard");
            }

            return View(appointment);
        }

        [HttpPost]
        public IActionResult EditAppointment(int appointmentID,
                                             DateTime appointmentDate,
                                             string status)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Index", "Home");
            }

            var appointment = _context.Appointments.Find(appointmentID);

            if (appointment != null)
            {
                appointment.AppointmentDate = appointmentDate;
                appointment.Status = status;

                _context.SaveChanges();
            }

            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        public IActionResult AddDoctor(string name,
                                       string specialty,
                                       double clinicFee,
                                       int experienceYears,
                                       string phone,
                                       string description)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Index", "Home");
            }

            var doctor = new Doctor
            {
                Name = name,
                Specialty = specialty,
                ClinicFee = clinicFee,
                ExperienceYears = experienceYears,
                Phone = phone,
                Description = description
            };

            _context.Doctors.Add(doctor);
            _context.SaveChanges();

            return RedirectToAction("Dashboard");
        }

        public IActionResult EditDoctor(int id)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Index", "Home");
            }

            var doctor = _context.Doctors.Find(id);

            if (doctor == null)
            {
                return RedirectToAction("Dashboard");
            }

            return View(doctor);
        }

        [HttpPost]
        public IActionResult EditDoctor(Doctor doctor)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Index", "Home");
            }

            _context.Doctors.Update(doctor);
            _context.SaveChanges();

            return RedirectToAction("Dashboard");
        }

        public IActionResult DeleteDoctor(int id)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Index", "Home");
            }

            var doctor = _context.Doctors.Find(id);

            if (doctor != null)
            {
                _context.Doctors.Remove(doctor);
                _context.SaveChanges();
            }

            return RedirectToAction("Dashboard");
        }
    }
}