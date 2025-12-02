using BeFit.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

var builder = WebApplication.CreateBuilder(args);

// PostgreSQL
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false; // na dev łatwiej, w prod zaostrzyć
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>();

// --- POPRAWKA: Przekierowanie do Twojego kontrolera Account ---
builder.Services.ConfigureApplicationCookie(options =>
{
    // Zamiast domyślnego /Identity/Account/Login, użyj Twojego:
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied"; // Opcjonalnie
});
// -------------------------------------------------------------

builder.Services.AddControllersWithViews();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Seeding danych (Administrator)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        await SeedData.InitializeAsync(services);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred during data seeding.");
    }
}

app.Run();

// Klasa SeedData (musi tu być, aby seeding działał)
public static class SeedData
{
    private const string AdministratorRole = "Administrator";
    private const string AdminEmail = "admin@befit.com"; 
    private const string AdminPassword = "AdminPassword123!"; 

    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

        if (await roleManager.FindByNameAsync(AdministratorRole) == null)
        {
            await roleManager.CreateAsync(new IdentityRole(AdministratorRole));
        }

        var adminUser = await userManager.FindByEmailAsync(AdminEmail);
        
        if (adminUser == null)
        {
            var user = new IdentityUser
            {
                UserName = AdminEmail,
                Email = AdminEmail,
                EmailConfirmed = true 
            };
            
            var result = await userManager.CreateAsync(user, AdminPassword);

            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, AdministratorRole);
            }
        }
    }
}