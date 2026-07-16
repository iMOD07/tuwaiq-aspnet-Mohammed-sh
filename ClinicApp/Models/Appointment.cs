using System.ComponentModel.DataAnnotations;

namespace ClinicApp.Models {

    public class Appointment {

        public int Id { get; set; }

        public int DoctorId { get; set; }

        public int PatientId { get; set; }

        public DateTime AllocationDate { get; set; }

        public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;

        [MaxLength(200)]
        public string? Reason { get; set; }

        // Who booked it (Receptionist / Admin)
        public string? BookedByUserId { get; set; }


        public Doctor Doctor { get; set; } = null!;

        public Patient Patient { get; set; } = null!;

        public AppUser? BookedByUser { get; set; }

        public List<VisitNote> VisitNotes { get; set; } = new();
    }
}
