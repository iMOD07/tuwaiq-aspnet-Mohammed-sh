using ClinicApp.Models;
using System.ComponentModel.DataAnnotations;

namespace ClinicApp.ViewModels {

    public class AppointmentFilterVM {

        public int? Id { get; set; }

        [Display(Name = "Patient Name")]
        public string? PatientName { get; set; }

        [Display(Name = "Doctor Name")]
        public string? DoctorName { get; set; }

        public AppointmentStatus? Status { get; set; }

        [Display(Name = "Date From")]
        public DateTime? DateFrom { get; set; }

        [Display(Name = "Date To")]
        public DateTime? DateTo { get; set; }


        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 5;

        public int TotalRows { get; set; }

        public int TotalPages => (int) Math.Ceiling((double) TotalRows / PageSize);
    }
}
