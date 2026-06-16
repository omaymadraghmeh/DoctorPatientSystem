using ClinicSystem.Data;
using ClinicSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace ClinicSystem.Controllers
{
    public class AppointmentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AppointmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Book(string doctorName, string specialty)
        {
            ViewBag.DoctorName = doctorName;
            ViewBag.Specialty = specialty;

            return View();
        }

        [HttpPost]
        public IActionResult Book(string doctorName, string specialty, DateTime appointmentDate)
        {
            string patientName = HttpContext.Session.GetString("UserName");

            if (string.IsNullOrEmpty(patientName))
            {
                return RedirectToAction("Login", "Account");
            }

            var appointment = new Appointment
            {
                PatientName = patientName,
                DoctorName = doctorName,
                Specialty = specialty,
                AppointmentDate = appointmentDate,
                Status = "Pending"
            };

            _context.Appointments.Add(appointment);
            _context.SaveChanges();

            return RedirectToAction("MyAppointments");
        }

        public IActionResult MyAppointments()
        {
            string patientName = HttpContext.Session.GetString("UserName");

            if (string.IsNullOrEmpty(patientName))
            {
                return RedirectToAction("Login", "Account");
            }

            var appointments = _context.Appointments
                .Where(a => a.PatientName == patientName)
                .ToList();

            return View(appointments);
        }

        public IActionResult Cancel(int id)
        {
            var appointment = _context.Appointments.Find(id);

            if (appointment != null)
            {
                appointment.Status = "Cancelled";
                _context.SaveChanges();
            }

            return RedirectToAction("MyAppointments");
        }
    }
}