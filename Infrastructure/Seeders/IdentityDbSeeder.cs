using AppCore.Identity;
using Infrastructure.EntityFramework.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Seeders;

public class IdentityDbSeeder(
    UserManager<AppUser> userManager,
    RoleManager<AppRole> roleManager,
    ILogger<IdentityDbSeeder> logger) : IDataSeeder
{
    public int Order => 1;

    public async Task SeedAsync()
    {
        await SeedRolesAsync();
        await SeedUsersAsync();
    }

    private async Task SeedRolesAsync()
    {
        var roles = new[]
        {
            new AppRole(UserRole.Administrator.ToString(), "Pełny dostęp do systemu."),
            new AppRole(UserRole.ParkingOperator.ToString(), "Operator parkingu — zarządzanie bramkami i obrazami."),
            new AppRole(UserRole.RegisteredUser.ToString(), "Zarejestrowany użytkownik — odczyt stanu parkingu."),
            new AppRole(UserRole.Manager.ToString(), "Manager — raporty i analityka.")
        };

        foreach (var role in roles)
        {
            if (await roleManager.RoleExistsAsync(role.Name!)) continue;
            var result = await roleManager.CreateAsync(role);
            if (!result.Succeeded)
                logger.LogError("Błąd tworzenia roli {Role}: {Errors}", role.Name, FormatErrors(result));
        }
    }

    private async Task SeedUsersAsync()
    {
        var users = new[]
        {
            new SeedUser(
                Id: "F5BADE14-6CC8-42A2-9A44-9842DA2D9280",
                Email: "admin@app.pl",
                FirstName: "Adam",
                LastName: "Administrator",
                Department: "IT",
                Password: "Admin@123!",
                Role: UserRole.Administrator),
            new SeedUser(
                Id: "93A7FFDD-057F-4021-9C68-FE06951FFA65",
                Email: "operator@app.pl",
                FirstName: "Jan",
                LastName: "Kowalski",
                Department: "Operations",
                Password: "Operator@123!",
                Role: UserRole.ParkingOperator),
            new SeedUser(
                Id: "3D4769E2-1C75-43E1-A5BB-1F71C68E9F57",
                Email: "user@app.pl",
                FirstName: "Anna",
                LastName: "Nowak",
                Department: "External",
                Password: "User@123!",
                Role: UserRole.RegisteredUser),
            new SeedUser(
                Id: "6E72A4D1-0C8E-4F37-9C2D-B0A2A88E1D44",
                Email: "manager@app.pl",
                FirstName: "Marek",
                LastName: "Manager",
                Department: "Reports",
                Password: "Manager@123!",
                Role: UserRole.Manager)
        };

        foreach (var u in users)
            await CreateUserAsync(u);
    }

    private async Task CreateUserAsync(SeedUser seed)
    {
        if (await userManager.FindByEmailAsync(seed.Email) is not null)
        {
            logger.LogInformation("Użytkownik {Email} już istnieje — pomijam.", seed.Email);
            return;
        }

        var user = new AppUser
        {
            Id = seed.Id,
            UserName = seed.Email,
            NormalizedUserName = seed.Email.ToUpper(),
            NormalizedEmail = seed.Email.ToUpper(),
            Email = seed.Email,
            EmailConfirmed = true,
            LockoutEnabled = true,
            FirstName = seed.FirstName,
            LastName = seed.LastName,
            FullName = $"{seed.FirstName} {seed.LastName}",
            Department = seed.Department,
            Status = SystemUserStatus.Active
        };

        var createResult = await userManager.CreateAsync(user, seed.Password);
        if (!createResult.Succeeded)
        {
            logger.LogError("Błąd tworzenia użytkownika {Email}: {Errors}", seed.Email, FormatErrors(createResult));
            return;
        }

        var roleResult = await userManager.AddToRoleAsync(user, seed.Role.ToString());
        if (!roleResult.Succeeded)
        {
            logger.LogError("Błąd przypisania roli {Role} dla {Email}: {Errors}", seed.Role, seed.Email, FormatErrors(roleResult));
            return;
        }

        logger.LogInformation("Utworzono użytkownika {Email} z rolą {Role}.", seed.Email, seed.Role);
    }

    private static string FormatErrors(IdentityResult result) =>
        string.Join("; ", result.Errors.Select(e => e.Description));
}
