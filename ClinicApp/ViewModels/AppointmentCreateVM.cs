using ClinicApp.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ClinicApp.ViewModels {

    public class AppointmentCreateVM {

        [Required]
        [Display(Name = "Patient")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a patient")]
        public int PatientId { get; set; }

        [Required]
        [Display(Name = "Doctor")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a doctor")]
        public int DoctorId { get; set; }

        [Required]
        [Display(Name = "Date & Time")]
        public DateTime AllocationDate { get; set; } = DateTime.Now.Date.AddDays(1).AddHours(9);

        [MaxLength(200)]
        public string? Reason { get; set; }


        public List<SelectListItem> Patients { get; set; } = new();

        public List<SelectListItem> Doctors { get; set; } = new();


        public Appointment ToAppointment(string? bookedByUserId) {
            return new Appointment {
                PatientId = PatientId,
                DoctorId = DoctorId,
                AllocationDate = AllocationDate,
                Reason = Reason,
                Status = AppointmentStatus.Scheduled,
                BookedByUserId = bookedByUserId
            };
        }
    }
}
