using ClinicApp.Models;
using ClinicApp.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ClinicApp.Controllers {

    // Story R1 - Login to the System
    public class AccountController : Controller {

        private readonly SignInManager<AppUser> _signInManager;
        private readonly UserManager<AppUser> _userManager;

        public AccountController(SignInManager<AppUser> signInManager, UserManager<AppUser> userManager) {
            _signInManager = signInManager;
            _userManager = userManager;
        }


        public IActionResult Login(string? returnUrl = null) {
            if (User.Identity != null && User.Identity.IsAuthenticated) {
                return RedirectToAction("Index", "Home");
            }
            return View(new LoginVM { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginVM vm) {

            if (!ModelState.IsValid) {
                return View(vm);
            }

            var user = await _userManager.FindByNameAsync(vm.UserName);

            if (user == null) {
                ModelState.AddModelError(string.Empty, "Invalid username or password.");
                return View(vm);
            }

            // Story A5 - deactivated accounts cannot sign in
            if (!user.IsActive) {
                ModelState.AddModelError(string.Empty, "This account is deactivated. Please contact the administrator.");
                return View(vm);
            }

            var result = await _signInManager.PasswordSignInAsync(user, vm.Password, vm.RememberMe, lockoutOnFailure: false);

            if (!result.Succeeded) {
                ModelState.AddModelError(string.Empty, "Invalid username or password.");
                return View(vm);
            }

            if (!string.IsNullOrEmpty(vm.ReturnUrl) && Url.IsLocalUrl(vm.ReturnUrl)) {
                return Redirect(vm.ReturnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout() {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }

        public IActionResult AccessDenied() {
            return View();
        }
    }
}
