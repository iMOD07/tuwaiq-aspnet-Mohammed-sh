using ClinicApp.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ClinicApp.ViewModels {

    public class AppointmentUpdateVM {

        public int Id { get; set; }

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
        public DateTime AllocationDate { get; set; }

        [MaxLength(200)]
        public string? Reason { get; set; }

        public AppointmentStatus Status { get; set; }


        public List<SelectListItem> Patients { get; set; } = new();

        public List<SelectListItem> Doctors { get; set; } = new();


        public void ToAppointment(Appointment appointment) {
            appointment.PatientId = PatientId;
            appointment.DoctorId = DoctorId;
            appointment.AllocationDate = AllocationDate;
            appointment.Reason = Reason;
            appointment.Status = Status;
        }
    }
}
