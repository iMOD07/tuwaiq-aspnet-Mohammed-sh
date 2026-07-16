using System.ComponentModel.DataAnnotations;

namespace ClinicApp.Models {

    public class VisitNote {

        public int Id { get; set; }

        public int AppointmentId { get; set; }

        [MaxLength(2000)]
        public string Note { get; set; } = null!;

        public DateTime CreatedAt { get; set; }

        public Appointment Appointment { get; set; } = null!;
    }
}
