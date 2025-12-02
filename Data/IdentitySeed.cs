using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging; // Wymagane dla ILogger
using System;
using System.Threading.Tasks;

namespace BeFit.Data
{
    // Klasa może pozostać statyczna, ale nie będzie już próbowała pobrać loggera dla siebie.
    public static class IdentitySeed 
    {
        private const string AdminRole = "Administrator";
        private const string AdminEmail = "admin@befit.pl"; 
        private const string AdminPassword = "AdminPassword123!"; 

        // Zmieniona sygnatura: przyjmuje loggera z zewnątrz
        public static async Task SeedRolesAndAdminUserAsync(IServiceProvider serviceProvider, ILogger logger)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
            // logger jest teraz dostępny jako argument

            try
            {
                // 1. Utwórz rolę Administratora, jeśli nie istnieje
                if (!await roleManager.RoleExistsAsync(AdminRole))
                {
                    logger.LogInformation("Tworzenie roli: {RoleName}", AdminRole);
                    await roleManager.CreateAsync(new IdentityRole(AdminRole));
                }

                // 2. Utwórz użytkownika Administratora, jeśli nie istnieje
                var adminUser = await userManager.FindByEmailAsync(AdminEmail);
                if (adminUser == null)
                {
                    logger.LogInformation("Tworzenie konta administratora: {Email}", AdminEmail);
                    adminUser = new IdentityUser
                    {
                        UserName = AdminEmail,
                        Email = AdminEmail,
                        EmailConfirmed = true 
                    };

                    var result = await userManager.CreateAsync(adminUser, AdminPassword);
                    if (result.Succeeded)
                    {
                        // 3. Przypisz rolę Administratora do użytkownika
                        await userManager.AddToRoleAsync(adminUser, AdminRole);
                        logger.LogInformation("Pomyślnie utworzono i przypisano rolę Administratora.");
                    }
                    else
                    {
                        logger.LogError("Błąd podczas tworzenia konta administratora: {Errors}", string.Join(", ", result.Errors.Select(e => e.Description)));
                    }
                }
                else
                {
                    // Upewnij się, że istniejący użytkownik ma przypisaną rolę
                    if (!await userManager.IsInRoleAsync(adminUser, AdminRole))
                    {
                        await userManager.AddToRoleAsync(adminUser, AdminRole);
                        logger.LogInformation("Przypisano rolę Administratora do istniejącego konta: {Email}", AdminEmail);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Wystąpił błąd podczas seedowania bazy danych i tworzenia konta administratora.");
            }
        }
    }
}