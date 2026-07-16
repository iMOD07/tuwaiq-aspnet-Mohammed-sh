namespace ClinicApp.ViewModels {

    public class AppointmentFilteredListVM {

        public List<AppointmentReadVM> Appointments { get; set; } = new();

        public AppointmentFilterVM Filter { get; set; } = new();
    }
}
