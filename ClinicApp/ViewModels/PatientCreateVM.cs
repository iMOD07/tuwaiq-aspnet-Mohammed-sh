using ClinicApp.Helpers;
using ClinicApp.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicApp.ViewModels {
    public class PatientCreateVM {

        [MaxLength(100)]
        public string FullName { get; set; }

        [MaxLength(10)]
        [Display(Name = "National Id")]
        public string NationalId { get; set; }

        [MaxLength(150)]
        [EmailAddress]
        public string Email { get; set; }

        [MaxLength(20)]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; }

        [NotFutureDate(ErrorMessage = "Date of birth can't be a future date")]
        [Display(Name = "Date of Birth")]
        public DateTime DateOfBirth { get; set; } = DateTime.Now;


        public Patient ToPatient() {
            return new Patient {
                FullName = FullName,
                NationalId = NationalId,
                Email = Email,
                PhoneNumber = PhoneNumber,
                DateOfBirth = DateOfBirth
            };
        }
    }
}
