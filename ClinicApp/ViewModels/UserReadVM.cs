namespace ClinicApp.ViewModels {

    public class UserReadVM {

        public string Id { get; set; } = "";

        public string UserName { get; set; } = "";

        public string FullName { get; set; } = "";

        public string? Email { get; set; }

        public bool IsActive { get; set; }

        public List<string> Roles { get; set; } = new();

        public string? DoctorName { get; set; }

        public string RolesText => Roles.Count == 0 ? "-" : string.Join(", ", Roles);
    }
}
