using AppCore.Identity;

namespace Infrastructure.Seeders;

internal record SeedUser(
    string Id,
    string Email,
    string FirstName,
    string LastName,
    string Department,
    string Password,
    UserRole Role
);
