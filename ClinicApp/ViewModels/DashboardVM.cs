namespace ClinicApp.ViewModels {

    public class DashboardVM {

        public int TotalDoctors { get; set; }

        public int TotalPatients { get; set; }

        public int TodayAppointments { get; set; }

        public int ScheduledAppointments { get; set; }

        public int MyUpcoming { get; set; }

        public bool DoctorProfileMissing { get; set; }
    }
}
