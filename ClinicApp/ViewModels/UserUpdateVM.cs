using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ClinicApp.ViewModels {

    public class UserUpdateVM {

        public string Id { get; set; } = "";

        [Display(Name = "Username")]
        public string UserName { get; set; } = "";

        [Required]
        [MaxLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = null!;

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; } = null!;

        [Required]
        [Display(Name = "Role")]
        public string Role { get; set; } = null!;

        [Display(Name = "Active")]
        public bool IsActive { get; set; }

        [Display(Name = "Link to Doctor profile")]
        public int? DoctorId { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "New Password (leave empty to keep)")]
        public string? NewPassword { get; set; }


        public List<SelectListItem> Roles { get; set; } = new();

        public List<SelectListItem> Doctors { get; set; } = new();
    }
}
