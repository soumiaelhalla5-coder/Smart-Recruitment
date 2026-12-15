using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Smart_Recruitment.Models;
using SmartRecruitment.Services;

namespace SmartRecruitment.Data;

public static class DbInitializer
{
    public const string AdminEmail = "admin@smartrecruitment.com";
    public const string AdminPassword = "Admin@12345";

    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();

        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<PasswordHasherService>();

        // Applique les migrations (crée les tables si besoin)
        await context.Database.MigrateAsync();

        if (!await context.Users.AnyAsync(u => u.Email == AdminEmail))
        {
            context.Users.Add(new User
            {
                FullName = "Administrateur",
                Email = AdminEmail,
                PasswordHash = hasher.Hash(AdminPassword),
                Role = "Admin",
                CreatedAt = DateTime.UtcNow
            });

            await context.SaveChangesAsync();
        }
    }
}