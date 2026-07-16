using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ClinicApp.Models {

    public static class DbSeeder {

        public const string AdminRole = "Admin";
        public const string DoctorRole = "Doctor";
        public const string ReceptionistRole = "Receptionist";

        public static readonly string[] AllRoles = [AdminRole, DoctorRole, ReceptionistRole];

        public static async Task SeedAsync(IServiceProvider services) {

            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<AppUser>>();
            var db = services.GetRequiredService<ClinicContext>();

            // 0) Make sure the schema is up to date
            db.Database.Migrate();

            // 1) Roles
            foreach (var role in AllRoles) {
                if (!await roleManager.RoleExistsAsync(role)) {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // 2) Default admin
            var admin = await userManager.FindByNameAsync("admin");
            if (admin == null) {
                admin = new AppUser {
                    UserName = "admin",
                    Email = "admin@clinic.com",
                    FullName = "System Administrator",
                    EmailConfirmed = true,
                    IsActive = true
                };
                await userManager.CreateAsync(admin, "Admin@123");
                await userManager.AddToRoleAsync(admin, AdminRole);
            }

            // 3) Demo receptionist
            var reception = await userManager.FindByNameAsync("reception");
            if (reception == null) {
                reception = new AppUser {
                    UserName = "reception",
                    Email = "reception@clinic.com",
                    FullName = "Front Desk",
                    EmailConfirmed = true,
                    IsActive = true
                };
                await userManager.CreateAsync(reception, "Reception@123");
                await userManager.AddToRoleAsync(reception, ReceptionistRole);
            }

            // 4) Demo doctor account linked to Doctor profile Id = 1 (Ahmed)
            var doctorUser = await userManager.FindByNameAsync("ahmed");
            if (doctorUser == null) {
                doctorUser = new AppUser {
                    UserName = "ahmed",
                    Email = "ahmed@clinic.com",
                    FullName = "Dr. Ahmed",
                    EmailConfirmed = true,
                    IsActive = true
                };
                await userManager.CreateAsync(doctorUser, "Doctor@123");
                await userManager.AddToRoleAsync(doctorUser, DoctorRole);

                var doctorProfile = db.Doctors.FirstOrDefault(d => d.Id == 1);
                if (doctorProfile != null && doctorProfile.UserId == null) {
                    doctorProfile.UserId = doctorUser.Id;
                    db.SaveChanges();
                }
            }
        }
    }
}
