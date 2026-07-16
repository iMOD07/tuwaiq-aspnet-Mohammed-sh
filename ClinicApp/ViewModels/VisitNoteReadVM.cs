namespace ClinicApp.ViewModels {

    public class VisitNoteReadVM {

        public int Id { get; set; }

        public string Note { get; set; } = "";

        public DateTime CreatedAt { get; set; }

        public string FormattedCreatedAt => CreatedAt.ToString("dd-MMM-yyyy hh:mm tt");
    }
}
