using ClinicApp.Models;
using ClinicApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ClinicApp.Controllers {

    // Stories A1 (Create User Accounts), A2 (Assign Roles), A5 (Manage Users)
    [Authorize(Roles = DbSeeder.AdminRole)]
    public class UserController : Controller {

        private readonly UserManager<AppUser> _userManager;
        private readonly ClinicContext _db;

        public UserController(UserManager<AppUser> userManager, ClinicContext db) {
            _userManager = userManager;
            _db = db;
        }


        // ---------------------------------------------------------------
        // Story A5 - list every account
        // ---------------------------------------------------------------
        public async Task<IActionResult> Index(string? q) {

            var users = await _userManager.Users
                .Where(u => q == null || u.UserName!.Contains(q) || u.FullName.Contains(q))
                .OrderBy(u => u.UserName)
                .ToListAsync();

            var doctors = await _db.Doctors
                .Where(d => d.UserId != null)
                .ToDictionaryAsync(d => d.UserId!, d => d.Name);

            var list = new List<UserReadVM>();

            foreach (var u in users) {
                list.Add(new UserReadVM {
                    Id = u.Id,
                    UserName = u.UserName ?? "",
                    FullName = u.FullName,
                    Email = u.Email,
                    IsActive = u.IsActive,
                    Roles = (await _userManager.GetRolesAsync(u)).ToList(),
                    DoctorName = doctors.ContainsKey(u.Id) ? doctors[u.Id] : null
                });
            }

            ViewData["Query"] = q;
            return View(list);
        }


        // ---------------------------------------------------------------
        // Stories A1 + A2 - create account and assign role
        // ---------------------------------------------------------------
        public IActionResult Add() {
            var vm = new UserCreateVM();
            FillLists(vm);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(UserCreateVM vm) {

            if (!ModelState.IsValid) {
                FillLists(vm);
                return View(vm);
            }

            if (!DbSeeder.AllRoles.Contains(vm.Role)) {
                ModelState.AddModelError(nameof(vm.Role), "Invalid role.");
                FillLists(vm);
                return View(vm);
            }

            var user = new AppUser {
                UserName = vm.UserName,
                Email = vm.Email,
                FullName = vm.FullName,
                EmailConfirmed = true,
                IsActive = true
            };

            var result = await _userManager.CreateAsync(user, vm.Password);

            if (!result.Succeeded) {
                foreach (var error in result.Errors) {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                FillLists(vm);
                return View(vm);
            }

            await _userManager.AddToRoleAsync(user, vm.Role);

            // Link the account to a Doctor profile so "My Appointments" works (D1)
            if (vm.Role == DbSeeder.DoctorRole && vm.DoctorId != null) {
                var doctor = _db.Doctors.SingleOrDefault(d => d.Id == vm.DoctorId);
                if (doctor != null) {
                    doctor.UserId = user.Id;
                    await _db.SaveChangesAsync();
                }
            }

            TempData["Success"] = $"User '{user.UserName}' created as {vm.Role}.";
            return RedirectToAction(nameof(Index));
        }


        // ---------------------------------------------------------------
        // Story A5 - edit account / change role / reset password
        // ---------------------------------------------------------------
        public async Task<IActionResult> Update(string id) {

            var user = await _userManager.FindByIdAsync(id);

            if (user == null) {
                return NotFound();
            }

            var roles = await _userManager.GetRolesAsync(user);
            var doctor = _db.Doctors.FirstOrDefault(d => d.UserId == user.Id);

            var vm = new UserUpdateVM {
                Id = user.Id,
                UserName = user.UserName ?? "",
                FullName = user.FullName,
                Email = user.Email ?? "",
                IsActive = user.IsActive,
                Role = roles.FirstOrDefault() ?? "",
                DoctorId = doctor?.Id
            };

            FillLists(vm, user.Id);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(string id, UserUpdateVM vm) {

            var user = await _userManager.FindByIdAsync(id);

            if (user == null) {
                return NotFound();
            }

            if (!ModelState.IsValid) {
                vm.Id = id;
                vm.UserName = user.UserName ?? "";
                FillLists(vm, id);
                return View(vm);
            }

            user.FullName = vm.FullName;
            user.Email = vm.Email;
            user.IsActive = vm.IsActive;

            var updateResult = await _userManager.UpdateAsync(user);

            if (!updateResult.Succeeded) {
                foreach (var error in updateResult.Errors) {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                vm.Id = id;
                vm.UserName = user.UserName ?? "";
                FillLists(vm, id);
                return View(vm);
            }

            // Story A2 - re-assign role
            var currentRoles = await _userManager.GetRolesAsync(user);
            if (!currentRoles.Contains(vm.Role)) {
                await _userManager.RemoveFromRolesAsync(user, currentRoles);
                await _userManager.AddToRoleAsync(user, vm.Role);
            }

            // Re-link doctor profile
            var linked = _db.Doctors.FirstOrDefault(d => d.UserId == user.Id);
            if (linked != null && linked.Id != vm.DoctorId) {
                linked.UserId = null;
            }
            if (vm.Role == DbSeeder.DoctorRole && vm.DoctorId != null) {
                var doctor = _db.Doctors.SingleOrDefault(d => d.Id == vm.DoctorId);
                if (doctor != null) {
                    doctor.UserId = user.Id;
                }
            }
            await _db.SaveChangesAsync();

            // Optional password reset
            if (!string.IsNullOrWhiteSpace(vm.NewPassword)) {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var resetResult = await _userManager.ResetPasswordAsync(user, token, vm.NewPassword);

                if (!resetResult.Succeeded) {
                    foreach (var error in resetResult.Errors) {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                    vm.Id = id;
                    vm.UserName = user.UserName ?? "";
                    FillLists(vm, id);
                    return View(vm);
                }
            }

            TempData["Success"] = $"User '{user.UserName}' updated.";
            return RedirectToAction(nameof(Index));
        }


        // ---------------------------------------------------------------
        // Story A5 - deactivate / reactivate  (POST only)
        // ---------------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(string id) {

            var user = await _userManager.FindByIdAsync(id);

            if (user == null) {
                return NotFound();
            }

            if (user.Id == _userManager.GetUserId(User)) {
                TempData["Error"] = "You cannot deactivate your own account.";
                return RedirectToAction(nameof(Index));
            }

            user.IsActive = !user.IsActive;
            await _userManager.UpdateAsync(user);
            await _userManager.UpdateSecurityStampAsync(user);

            TempData["Success"] = $"User '{user.UserName}' is now {(user.IsActive ? "active" : "deactivated")}.";
            return RedirectToAction(nameof(Index));
        }


        // ===============================================================
        private List<SelectListItem> RoleList() {
            return DbSeeder.AllRoles
                .Select(r => new SelectListItem { Value = r, Text = r })
                .ToList();
        }

        private List<SelectListItem> DoctorList(string? currentUserId = null) {
            return _db.Doctors
                .Where(d => d.UserId == null || d.UserId == currentUserId)
                .OrderBy(d => d.Name)
                .Select(d => new SelectListItem { Value = d.Id.ToString(), Text = d.Name })
                .ToList();
        }

        private void FillLists(UserCreateVM vm) {
            vm.Roles = RoleList();
            vm.Doctors = DoctorList();
        }

        private void FillLists(UserUpdateVM vm, string userId) {
            vm.Roles = RoleList();
            vm.Doctors = DoctorList(userId);
        }
    }
}
