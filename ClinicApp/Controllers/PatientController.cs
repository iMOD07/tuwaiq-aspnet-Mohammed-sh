using ClinicApp.Models;
using ClinicApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicApp.Controllers {

    // Stories R4 (Register New Patient), R5 (Search Patients), D2 (View Patient Info)
    [Authorize]
    public class PatientController : Controller {

        private readonly ClinicContext _db;

        public PatientController(ClinicContext db)
        {
            _db = db;
        }


        public IActionResult Index(PatientFilterVM vm) {

            var initQuery = _db.Patients
                .Where(p => vm.Id == null || p.Id == vm.Id)
                .Where(p => vm.FullName == null || p.FullName.Contains(vm.FullName))
                .Where(p => vm.NationalId == null || p.NationalId.Contains(vm.NationalId))
                .Where(p => vm.DateOfBirthStart == null || p.DateOfBirth >= vm.DateOfBirthStart)
                .Where(p => vm.DateOfBirthEnd == null || p.DateOfBirth <= vm.DateOfBirthEnd);

            vm.TotalRows = initQuery.Count();

            var patients = initQuery
                .Select(p => p.ToPatientReadVM())
                .Skip((vm.Page - 1) * vm.PageSize)
                .Take(vm.PageSize)
                .ToList();


            return View(new PatientFilteredListVM { Patients = patients, Filter = vm });
        }

        public IActionResult Details(int id) {
            var patient = _db.Patients.Single(p => p.Id == id).ToPatientReadVM();
            return View(patient);
        }


        [Authorize(Roles = DbSeeder.AdminRole + "," + DbSeeder.ReceptionistRole)]
        public IActionResult Add() {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = DbSeeder.AdminRole + "," + DbSeeder.ReceptionistRole)]
        public IActionResult Add(PatientCreateVM vm) {

            if (!ModelState.IsValid) {
                return View(vm);
            }

            var patient = vm.ToPatient();
            _db.Patients.Add(patient);
            _db.SaveChanges();

            return RedirectToAction(nameof(Details), new { patient.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = DbSeeder.AdminRole)]
        public IActionResult Delete(int id) {
            var patient = _db.Patients.SingleOrDefault(p => p.Id == id);

            if (patient == null) {
                return NotFound();
            }

            _db.Patients.Remove(patient);
            _db.SaveChanges();

            return NoContent();
        }

        [Authorize(Roles = DbSeeder.AdminRole + "," + DbSeeder.ReceptionistRole)]
        public IActionResult Update(int id) {
            var patient = _db.Patients.Single(p => p.Id == id).ToPatientUpdateVM();
            return View(patient);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = DbSeeder.AdminRole + "," + DbSeeder.ReceptionistRole)]
        public IActionResult Update(int id, PatientUpdateVM vm) {

            if (!ModelState.IsValid) {
                return View(vm);
            }

            var patient = _db.Patients.Single(p => p.Id == id);
            vm.ToPatient(patient);
            _db.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}
