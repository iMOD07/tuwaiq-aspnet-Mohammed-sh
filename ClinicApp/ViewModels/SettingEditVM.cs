using ClinicApp.Models;
using System.ComponentModel.DataAnnotations;

namespace ClinicApp.ViewModels {

    public class SettingEditVM {

        public int Id { get; set; }

        [Display(Name = "Key")]
        public string Key { get; set; } = "";

        [Required]
        [MaxLength(500)]
        [Display(Name = "Value")]
        public string Value { get; set; } = null!;

        public string? Description { get; set; }


        public static SettingEditVM From(SystemSetting s) {
            return new SettingEditVM {
                Id = s.Id,
                Key = s.Key,
                Value = s.Value,
                Description = s.Description
            };
        }
    }
}
