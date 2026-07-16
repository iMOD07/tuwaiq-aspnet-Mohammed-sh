using ClinicApp.Models;
using ClinicApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicApp.Controllers {

    // Story A4 - Configure System Settings
    [Authorize(Roles = DbSeeder.AdminRole)]
    public class SettingController : Controller {

        private readonly ClinicContext _db;

        public SettingController(ClinicContext db) {
            _db = db;
        }


        public IActionResult Index() {
            var settings = _db.SystemSettings
                .OrderBy(s => s.Id)
                .Select(s => new SettingEditVM {
                    Id = s.Id,
                    Key = s.Key,
                    Value = s.Value,
                    Description = s.Description
                })
                .ToList();

            return View(settings);
        }

        public IActionResult Update(int id) {
            var setting = _db.SystemSettings.SingleOrDefault(s => s.Id == id);

            if (setting == null) {
                return NotFound();
            }

            return View(SettingEditVM.From(setting));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update(int id, SettingEditVM vm) {

            var setting = _db.SystemSettings.SingleOrDefault(s => s.Id == id);

            if (setting == null) {
                return NotFound();
            }

            if (!ModelState.IsValid) {
                vm.Key = setting.Key;
                vm.Description = setting.Description;
                return View(vm);
            }

            setting.Value = vm.Value;
            _db.SaveChanges();

            TempData["Success"] = $"Setting '{setting.Key}' updated.";
            return RedirectToAction(nameof(Index));
        }
    }
}
