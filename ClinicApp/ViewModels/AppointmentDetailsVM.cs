namespace ClinicApp.ViewModels {

    public class AppointmentDetailsVM {

        public AppointmentReadVM Appointment { get; set; } = new();

        public PatientReadVM Patient { get; set; } = new();

        public List<VisitNoteReadVM> Notes { get; set; } = new();

        public bool CanEditClinical { get; set; }
    }
}
