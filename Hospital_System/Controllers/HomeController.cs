using Hospital_System.DataAccess;
using Hospital_System.Models;
using Hospital_System.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace Hospital_System.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController()
        {
            _context = new ApplicationDbContext();
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }




        public IActionResult Doctors()
        {
            var doctors = _context.Doctors.AsQueryable();
            return View(doctors.AsEnumerable());
        }


        [HttpGet]
        public IActionResult Appointment(int id)
        {
            var doctors = _context.Doctors.AsQueryable();
            var doctor = doctors.SingleOrDefault(d => d.Id == id);
            if (doctor is null)
            {
                return NotFound();
            }

            return View(doctor);
        }


        [HttpPost]
        public IActionResult Appointment(Appointment appointment)
        {
            appointment.Id = 0;
            _context.Appointments.Add(appointment);
            _context.SaveChanges();
            return RedirectToAction(nameof(AppointmentList));
        }


       
        public IActionResult AppointmentList()
        {
            var appointments = _context.Appointments.AsQueryable().Include(a=>a.Doctor);
            return View(appointments);
        }





        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
