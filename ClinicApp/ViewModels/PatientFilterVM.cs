using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicApp.ViewModels {
    public class PatientFilterVM {

        public int? Id { get; set; }

        [Display(Name = "Full Name")]
        public string? FullName { get; set; }

        [Display(Name = "National Id")]
        public string? NationalId { get; set; }

        [Display(Name = "Birth Date Start")]
        public DateTime? DateOfBirthStart { get; set; }

        [Display(Name = "Birth Date End")]
        public DateTime? DateOfBirthEnd { get; set; }


        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 3;

        public int TotalRows { get; set; }

        public int TotalPages => (int) Math.Ceiling((double) TotalRows / PageSize);
    }
}
