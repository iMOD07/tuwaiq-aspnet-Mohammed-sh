using ClinicApp.Models;
using ClinicApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace ClinicApp.Controllers {

    public class HomeController : Controller {

        private readonly ILogger<HomeController> _logger;
        private readonly ClinicContext _db;
        private readonly UserManager<AppUser> _userManager;

        public HomeController(ILogger<HomeController> logger, ClinicContext db, UserManager<AppUser> userManager) {
            _logger = logger;
            _db = db;
            _userManager = userManager;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index() {

            if (User.Identity == null || !User.Identity.IsAuthenticated) {
                return RedirectToAction("Login", "Account");
            }

            var today = DateTime.Now.Date;
            var tomorrow = today.AddDays(1);

            var vm = new DashboardVM {
                TotalDoctors = _db.Doctors.Count(),
                TotalPatients = _db.Patients.Count(),
                TodayAppointments = _db.Appointments.Count(a => a.AllocationDate >= today && a.AllocationDate < tomorrow),
                ScheduledAppointments = _db.Appointments.Count(a => a.Status == AppointmentStatus.Scheduled)
            };

            if (User.IsInRole(DbSeeder.DoctorRole)) {
                var userId = _userManager.GetUserId(User);
                var doctor = await _db.Doctors.FirstOrDefaultAsync(d => d.UserId == userId);

                if (doctor != null) {
                    vm.MyUpcoming = _db.Appointments.Count(a =>
                        a.DoctorId == doctor.Id
                        && a.AllocationDate >= today
                        && a.Status == AppointmentStatus.Scheduled);
                }
                else {
                    vm.DoctorProfileMissing = true;
                }
            }

            return View(vm);
        }

        [AllowAnonymous]
        public IActionResult Privacy() {
            return View();
        }

        [AllowAnonymous]
        public IActionResult About() {
            return View();
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
