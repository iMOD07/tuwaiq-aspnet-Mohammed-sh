using System.ComponentModel.DataAnnotations;

namespace ClinicApp.Models {

    public class SystemSetting {

        public int Id { get; set; }

        [MaxLength(50)]
        public string Key { get; set; } = null!;

        [MaxLength(500)]
        public string Value { get; set; } = null!;

        [MaxLength(200)]
        public string? Description { get; set; }
    }
}
