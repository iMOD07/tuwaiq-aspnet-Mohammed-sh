using ClinicApp.Models;

namespace ClinicApp.Helpers {

    /// <summary>
    /// Reads clinic rules from SystemSettings (Story A4) and applies them
    /// when booking / rescheduling appointments.
    /// </summary>
    public class ClinicPolicy {

        private readonly ClinicContext _db;

        public ClinicPolicy(ClinicContext db) {
            _db = db;
        }

        public string Get(string key, string fallback) {
            var setting = _db.SystemSettings.FirstOrDefault(s => s.Key == key);
            return string.IsNullOrWhiteSpace(setting?.Value) ? fallback : setting!.Value;
        }

        private static List<string> Split(string raw) {
            return raw.Split(',', StringSplitOptions.RemoveEmptyEntries)
                      .Select(x => x.Trim())
                      .Where(x => x.Length > 0)
                      .ToList();
        }

        /// <summary>Returns an error message, or null when the slot is valid.</summary>
        public string? Validate(DateTime when) {

            var closedDays = Split(Get("ClosedDays", "Friday,Saturday"));
            if (closedDays.Any(d => string.Equals(d, when.DayOfWeek.ToString(), StringComparison.OrdinalIgnoreCase))) {
                return $"The clinic is closed on {when.DayOfWeek}.";
            }

            var holidays = Split(Get("Holidays", ""));
            if (holidays.Contains(when.ToString("yyyy-MM-dd"))) {
                return $"{when:dd-MMM-yyyy} is a clinic holiday.";
            }

            if (!TimeSpan.TryParse(Get("WorkingHoursStart", "08:00"), out var start)) {
                start = new TimeSpan(8, 0, 0);
            }
            if (!TimeSpan.TryParse(Get("WorkingHoursEnd", "17:00"), out var end)) {
                end = new TimeSpan(17, 0, 0);
            }

            var time = when.TimeOfDay;
            if (time < start || time > end) {
                return $"Appointment time must be within clinic working hours ({start:hh\\:mm} - {end:hh\\:mm}).";
            }

            return null;
        }
    }
}
