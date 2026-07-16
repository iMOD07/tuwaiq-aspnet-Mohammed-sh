using ClinicApp.Helpers;
using ClinicApp.Models;
using ClinicApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ClinicApp.Controllers {

    [Authorize]
    public class AppointmentController : Controller {

        private const string FrontDesk = DbSeeder.AdminRole + "," + DbSeeder.ReceptionistRole;

        private readonly ClinicContext _db;
        private readonly ClinicPolicy _policy;
        private readonly UserManager<AppUser> _userManager;

        public AppointmentController(ClinicContext db, ClinicPolicy policy, UserManager<AppUser> userManager) {
            _db = db;
            _policy = policy;
            _userManager = userManager;
        }


        // ---------------------------------------------------------------
        // Story A3 - View All Appointments  (Admin + Receptionist)
        // ---------------------------------------------------------------
        [Authorize(Roles = FrontDesk)]
        public IActionResult Index(AppointmentFilterVM vm) {

            var query = BaseQuery()
                .Where(a => vm.Id == null || a.Id == vm.Id)
                .Where(a => vm.PatientName == null || a.Patient.FullName.Contains(vm.PatientName))
                .Where(a => vm.DoctorName == null || a.Doctor.Name.Contains(vm.DoctorName))
                .Where(a => vm.Status == null || a.Status == vm.Status)
                .Where(a => vm.DateFrom == null || a.AllocationDate >= vm.DateFrom)
                .Where(a => vm.DateTo == null || a.AllocationDate <= vm.DateTo);

            vm.TotalRows = query.Count();

            var appointments = Project(query.OrderByDescending(a => a.AllocationDate))
                .Skip((vm.Page - 1) * vm.PageSize)
                .Take(vm.PageSize)
                .ToList();

            return View(new AppointmentFilteredListVM { Appointments = appointments, Filter = vm });
        }


        // ---------------------------------------------------------------
        // Story R6 - View Today's Appointments  (Admin + Receptionist)
        // ---------------------------------------------------------------
        [Authorize(Roles = FrontDesk)]
        public IActionResult Today() {

            var from = DateTime.Now.Date;
            var to = from.AddDays(1);

            var appointments = Project(
                    BaseQuery()
                        .Where(a => a.AllocationDate >= from && a.AllocationDate < to)
                        .OrderBy(a => a.AllocationDate))
                .ToList();

            ViewData["Today"] = from.ToString("dddd, dd-MMM-yyyy");
            return View(appointments);
        }


        // ---------------------------------------------------------------
        // Story D1 - Doctor views his own upcoming appointments
        // ---------------------------------------------------------------
        [Authorize(Roles = DbSeeder.DoctorRole)]
        public async Task<IActionResult> My(bool all = false) {

            var doctorId = await CurrentDoctorIdAsync();

            if (doctorId == null) {
                ViewData["NoProfile"] = true;
                return View(new List<AppointmentReadVM>());
            }

            var query = BaseQuery().Where(a => a.DoctorId == doctorId);

            if (!all) {
                // "Upcoming" = from today onwards and still active
                var from = DateTime.Now.Date;
                query = query.Where(a => a.AllocationDate >= from && a.Status == AppointmentStatus.Scheduled);
            }

            var appointments = Project(query.OrderBy(a => a.AllocationDate)).ToList();

            ViewData["ShowingAll"] = all;
            return View(appointments);
        }


        // ---------------------------------------------------------------
        // Story D2 - View Patient Info  +  D3 notes list
        // ---------------------------------------------------------------
        public async Task<IActionResult> Details(int id) {

            var appointment = await BaseQuery().SingleOrDefaultAsync(a => a.Id == id);

            if (appointment == null) {
                return NotFound();
            }

            // A doctor may only open his own appointments
            var isDoctor = User.IsInRole(DbSeeder.DoctorRole);
            var myDoctorId = isDoctor ? await CurrentDoctorIdAsync() : null;

            if (isDoctor && !User.IsInRole(DbSeeder.AdminRole) && appointment.DoctorId != myDoctorId) {
                return Forbid();
            }

            var vm = new AppointmentDetailsVM {
                Appointment = ToReadVM(appointment),
                Patient = appointment.Patient.ToPatientReadVM(),
                CanEditClinical = isDoctor && appointment.DoctorId == myDoctorId,
                Notes = _db.VisitNotes
                    .Where(n => n.AppointmentId == id)
                    .OrderByDescending(n => n.CreatedAt)
                    .Select(n => new VisitNoteReadVM {
                        Id = n.Id,
                        Note = n.Note,
                        CreatedAt = n.CreatedAt
                    })
                    .ToList()
            };

            return View(vm);
        }


        // ---------------------------------------------------------------
        // Story R2 - Create a New Appointment  (Admin + Receptionist)
        // ---------------------------------------------------------------
        [Authorize(Roles = FrontDesk)]
        public IActionResult Add() {
            var vm = new AppointmentCreateVM();
            FillLists(vm);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = FrontDesk)]
        public async Task<IActionResult> Add(AppointmentCreateVM vm) {

            ValidateSlot(vm.DoctorId, vm.AllocationDate, null);

            if (!ModelState.IsValid) {
                FillLists(vm);
                return View(vm);
            }

            var appointment = vm.ToAppointment(_userManager.GetUserId(User));
            _db.Appointments.Add(appointment);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Appointment booked successfully.";
            return RedirectToAction(nameof(Details), new { id = appointment.Id });
        }


        // ---------------------------------------------------------------
        // Story R3 - Reschedule  (Admin + Receptionist)
        // ---------------------------------------------------------------
        [Authorize(Roles = FrontDesk)]
        public IActionResult Update(int id) {

            var appointment = _db.Appointments.SingleOrDefault(a => a.Id == id);

            if (appointment == null) {
                return NotFound();
            }

            var vm = new AppointmentUpdateVM {
                Id = appointment.Id,
                PatientId = appointment.PatientId,
                DoctorId = appointment.DoctorId,
                AllocationDate = appointment.AllocationDate,
                Reason = appointment.Reason,
                Status = appointment.Status
            };

            FillLists(vm);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = FrontDesk)]
        public async Task<IActionResult> Update(int id, AppointmentUpdateVM vm) {

            var appointment = _db.Appointments.SingleOrDefault(a => a.Id == id);

            if (appointment == null) {
                return NotFound();
            }

            ValidateSlot(vm.DoctorId, vm.AllocationDate, id);

            if (!ModelState.IsValid) {
                vm.Id = id;
                FillLists(vm);
                return View(vm);
            }

            vm.ToAppointment(appointment);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Appointment rescheduled.";
            return RedirectToAction(nameof(Details), new { id });
        }


        // ---------------------------------------------------------------
        // Story R3 - Cancel  (POST only + AntiForgery)
        // ---------------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = FrontDesk)]
        public async Task<IActionResult> Cancel(int id) {

            var appointment = _db.Appointments.SingleOrDefault(a => a.Id == id);

            if (appointment == null) {
                return NotFound();
            }

            appointment.Status = AppointmentStatus.Cancelled;
            await _db.SaveChangesAsync();

            TempData["Success"] = $"Appointment #{id} cancelled.";
            return RedirectToAction(nameof(Index));
        }


        // ---------------------------------------------------------------
        // Story D4 - Update Appointment Status  (Doctor)
        // ---------------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = DbSeeder.DoctorRole)]
        public async Task<IActionResult> UpdateStatus(int id, AppointmentStatus status) {

            var appointment = _db.Appointments.SingleOrDefault(a => a.Id == id);

            if (appointment == null) {
                return NotFound();
            }

            var myDoctorId = await CurrentDoctorIdAsync();

            if (appointment.DoctorId != myDoctorId) {
                return Forbid();
            }

            if (status != AppointmentStatus.Completed && status != AppointmentStatus.Missed) {
                TempData["Error"] = "A doctor can only mark an appointment as Completed or Missed.";
                return RedirectToAction(nameof(Details), new { id });
            }

            appointment.Status = status;
            await _db.SaveChangesAsync();

            TempData["Success"] = $"Appointment marked as {status}.";
            return RedirectToAction(nameof(Details), new { id });
        }


        // ---------------------------------------------------------------
        // Story D3 - Add Visit Notes  (Doctor)
        // ---------------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = DbSeeder.DoctorRole)]
        public async Task<IActionResult> AddNote(int id, string note) {

            var appointment = _db.Appointments.SingleOrDefault(a => a.Id == id);

            if (appointment == null) {
                return NotFound();
            }

            var myDoctorId = await CurrentDoctorIdAsync();

            if (appointment.DoctorId != myDoctorId) {
                return Forbid();
            }

            if (string.IsNullOrWhiteSpace(note)) {
                TempData["Error"] = "The note cannot be empty.";
                return RedirectToAction(nameof(Details), new { id });
            }

            _db.VisitNotes.Add(new VisitNote {
                AppointmentId = id,
                Note = note.Trim(),
                CreatedAt = DateTime.Now
            });

            await _db.SaveChangesAsync();

            TempData["Success"] = "Visit note saved.";
            return RedirectToAction(nameof(Details), new { id });
        }


        // ===============================================================
        // Helpers
        // ===============================================================

        private IQueryable<Appointment> BaseQuery() {
            return _db.Appointments
                .Include(a => a.Doctor)
                .Include(a => a.Patient)
                .AsQueryable();
        }

        private static IQueryable<AppointmentReadVM> Project(IQueryable<Appointment> query) {
            return query.Select(a => new AppointmentReadVM {
                Id = a.Id,
                DoctorId = a.DoctorId,
                DoctorName = a.Doctor.Name,
                PatientId = a.PatientId,
                PatientName = a.Patient.FullName,
                PatientPhone = a.Patient.PhoneNumber,
                AllocationDate = a.AllocationDate,
                Status = a.Status,
                Reason = a.Reason,
                NotesCount = a.VisitNotes.Count
            });
        }

        private AppointmentReadVM ToReadVM(Appointment a) {
            return new AppointmentReadVM {
                Id = a.Id,
                DoctorId = a.DoctorId,
                DoctorName = a.Doctor.Name,
                PatientId = a.PatientId,
                PatientName = a.Patient.FullName,
                PatientPhone = a.Patient.PhoneNumber,
                AllocationDate = a.AllocationDate,
                Status = a.Status,
                Reason = a.Reason,
                NotesCount = _db.VisitNotes.Count(n => n.AppointmentId == a.Id)
            };
        }

        private async Task<int?> CurrentDoctorIdAsync() {
            var userId = _userManager.GetUserId(User);

            if (userId == null) {
                return null;
            }

            var doctor = await _db.Doctors.FirstOrDefaultAsync(d => d.UserId == userId);
            return doctor?.Id;
        }

        /// <summary>Applies clinic policy (A4) + double-booking check.</summary>
        private void ValidateSlot(int doctorId, DateTime when, int? currentAppointmentId) {

            var policyError = _policy.Validate(when);

            if (policyError != null) {
                ModelState.AddModelError(nameof(AppointmentCreateVM.AllocationDate), policyError);
                return;
            }

            var taken = _db.Appointments.Any(a =>
                a.DoctorId == doctorId
                && a.AllocationDate == when
                && a.Status != AppointmentStatus.Cancelled
                && (currentAppointmentId == null || a.Id != currentAppointmentId));

            if (taken) {
                ModelState.AddModelError(nameof(AppointmentCreateVM.AllocationDate),
                    "This doctor already has an appointment at that time.");
            }
        }

        private List<SelectListItem> PatientList() {
            return _db.Patients
                .OrderBy(p => p.FullName)
                .Select(p => new SelectListItem { Value = p.Id.ToString(), Text = p.FullName + " - " + p.NationalId })
                .ToList();
        }

        private List<SelectListItem> DoctorList() {
            return _db.Doctors
                .OrderBy(d => d.Name)
                .Select(d => new SelectListItem { Value = d.Id.ToString(), Text = d.Name })
                .ToList();
        }

        private void FillLists(AppointmentCreateVM vm) {
            vm.Patients = PatientList();
            vm.Doctors = DoctorList();
        }

        private void FillLists(AppointmentUpdateVM vm) {
            vm.Patients = PatientList();
            vm.Doctors = DoctorList();
        }
    }
}
