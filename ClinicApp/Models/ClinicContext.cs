using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ClinicApp.Models {

    public class ClinicContext : IdentityDbContext<AppUser> {

        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Speciality> Specialities { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<VisitNote> VisitNotes { get; set; }
        public DbSet<SystemSetting> SystemSettings { get; set; }

        public ClinicContext(DbContextOptions<ClinicContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder) {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Appointment>()
                .Property(a => a.AllocationDate)
                .HasDefaultValueSql("GetDate()");

            modelBuilder.Entity<Speciality>()
                .HasMany(d => d.Doctors)
                .WithMany(s => s.Specialities)
                .UsingEntity<DoctorSpeciality>();

            modelBuilder.Entity<Doctor>()
                .HasData([
                    new Doctor {Id =1, Name= "Ahmed", Salary=20000},
                    new Doctor {Id=2, Name= "Wael", Salary=10000},
                    new Doctor {Id=3, Name= "Fahad", Salary=25000},
                    ]);

            modelBuilder.Entity<Patient>()
                .HasIndex(p => p.NationalId)
                .IsUnique();

            modelBuilder.Entity<Patient>()
                .HasData([
                    new Patient {Id=1, FullName="Khalid Ali", NationalId="1011111111", Email="khalid@clinic.com", PhoneNumber="0551111111", DateOfBirth=new DateTime(1990, 1, 15)},
                    new Patient {Id=2, FullName="Sara Omar", NationalId="1022222222", Email="sara@clinic.com", PhoneNumber="0552222222", DateOfBirth=new DateTime(1995, 6, 20)},
                    new Patient {Id=3, FullName="Noura Faisal", NationalId="1033333333", Email="noura@clinic.com", PhoneNumber="0553333333", DateOfBirth=new DateTime(2000, 3, 10)},
                    ]);

            // ---------- Doctor <-> AppUser : One-to-One (optional) ----------
            modelBuilder.Entity<Doctor>()
                .HasOne(d => d.User)
                .WithOne(u => u.Doctor)
                .HasForeignKey<Doctor>(d => d.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            // ---------- Appointment -> Patient : One-to-Many ----------
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Patient)
                .WithMany(p => p.Appointments)
                .HasForeignKey(a => a.PatientId)
                .OnDelete(DeleteBehavior.Cascade);

            // ---------- Appointment -> Doctor : One-to-Many ----------
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Doctor)
                .WithMany(d => d.Appointments)
                .HasForeignKey(a => a.DoctorId)
                .OnDelete(DeleteBehavior.Cascade);

            // ---------- Appointment -> BookedByUser : NoAction (breaks cascade cycle) ----------
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.BookedByUser)
                .WithMany(u => u.BookedAppointments)
                .HasForeignKey(a => a.BookedByUserId)
                .OnDelete(DeleteBehavior.NoAction);

            // ---------- VisitNote -> Appointment : One-to-Many ----------
            modelBuilder.Entity<VisitNote>()
                .HasOne(v => v.Appointment)
                .WithMany(a => a.VisitNotes)
                .HasForeignKey(v => v.AppointmentId)
                .OnDelete(DeleteBehavior.Cascade);

            // ---------- SystemSetting (A4) ----------
            modelBuilder.Entity<SystemSetting>()
                .HasIndex(s => s.Key)
                .IsUnique();

            modelBuilder.Entity<SystemSetting>()
                .HasData([
                    new SystemSetting {Id=1, Key="ClinicName", Value="Tuwaiq Clinic", Description="Clinic display name"},
                    new SystemSetting {Id=2, Key="WorkingHoursStart", Value="08:00", Description="Clinic opening time (HH:mm)"},
                    new SystemSetting {Id=3, Key="WorkingHoursEnd", Value="17:00", Description="Clinic closing time (HH:mm)"},
                    new SystemSetting {Id=4, Key="ClosedDays", Value="Friday,Saturday", Description="Weekly days off (comma separated)"},
                    new SystemSetting {Id=5, Key="Holidays", Value="", Description="Holiday dates yyyy-MM-dd (comma separated)"},
                    new SystemSetting {Id=6, Key="AppointmentDurationMinutes", Value="30", Description="Default slot length in minutes"},
                    ]);
        }
    }
}
