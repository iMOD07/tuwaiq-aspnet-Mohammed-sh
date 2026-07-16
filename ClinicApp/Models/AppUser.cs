using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace ClinicApp.Models {

    public class AppUser : IdentityUser {

        [MaxLength(100)]
        public string FullName { get; set; } = null!;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // A doctor account is linked to one Doctor profile (1:1, optional)
        public Doctor? Doctor { get; set; }

        // Appointments this user booked (Receptionist)
        public List<Appointment> BookedAppointments { get; set; } = new();
    }
}
