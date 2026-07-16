using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ClinicApp.ViewModels {

    public class UserCreateVM {

        [Required]
        [MaxLength(50)]
        [Display(Name = "Username")]
        public string UserName { get; set; } = null!;

        [Required]
        [MaxLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = null!;

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; } = null!;

        [Required]
        [DataType(DataType.Password)]
        [MinLength(6)]
        public string Password { get; set; } = null!;

        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [Compare(nameof(Password), ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; } = null!;

        [Required]
        [Display(Name = "Role")]
        public string Role { get; set; } = null!;

        [Display(Name = "Link to Doctor profile")]
        public int? DoctorId { get; set; }


        public List<SelectListItem> Roles { get; set; } = new();

        public List<SelectListItem> Doctors { get; set; } = new();
    }
}
