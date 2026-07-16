using ClinicApp.ViewModels;
using System.ComponentModel.DataAnnotations;

namespace ClinicApp.Models {

    public class Doctor {

        public int Id { get; set; }

        [MaxLength(100)]
        public string Name { get; set; } = null!;

        public DateTime HireDate { get; set; }

        public double Salary { get; set; }

        // Links the Doctor profile to a login account (A2 / D1)
        public string? UserId { get; set; }


        public AppUser? User { get; set; }

        public List<Appointment> Appointments { get; set; } = new();

        public List<Speciality> Specialities { get; set; } = new();


        public DoctorReadVM ToDoctorReadVM() {
            return new DoctorReadVM {
                Id = Id,
                Name = Name,
                HireDate = HireDate,
                Salary = Salary,
            };
        }

        public DoctorUpdateVM ToDoctorUpdateVM() {
            return new DoctorUpdateVM {
                Name = Name,
                HireDate = HireDate,
                Salary = Salary,
            };
        }
    }
}
