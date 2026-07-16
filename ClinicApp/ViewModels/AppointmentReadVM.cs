using ClinicApp.Models;

namespace ClinicApp.ViewModels {

    public class AppointmentReadVM {

        public int Id { get; set; }

        public int DoctorId { get; set; }

        public string DoctorName { get; set; } = "";

        public int PatientId { get; set; }

        public string PatientName { get; set; } = "";

        public string PatientPhone { get; set; } = "";

        public DateTime AllocationDate { get; set; }

        public AppointmentStatus Status { get; set; }

        public string? Reason { get; set; }

        public int NotesCount { get; set; }


        public string FormattedDate => AllocationDate.ToString("dd-MMM-yyyy");

        public string FormattedTime => AllocationDate.ToString("HH:mm");

        /// <summary>Drives both the status pill and the row rail in the day-book table.</summary>
        public string StatusCss => Status switch {
            AppointmentStatus.Scheduled => "st-scheduled",
            AppointmentStatus.Completed => "st-completed",
            AppointmentStatus.Missed => "st-missed",
            AppointmentStatus.Cancelled => "st-cancelled",
            _ => "st-cancelled"
        };
    }
}
