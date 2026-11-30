using System.Security.Cryptography;
using System.Text;
using PISMS_Project.Models;
using Microsoft.EntityFrameworkCore;

namespace PISMS_Project.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services, IConfiguration configuration)
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("DbInitializer");
        try
        {
            // Create the schema when this is a new LocalDB database.
            // Schema changes should be delivered through EF Core migrations.
            await context.Database.EnsureCreatedAsync();

            var username = configuration["SeedAdmin:Username"] ?? "admin";
            var password = configuration["SeedAdmin:Password"] ?? "Admin1234";
            var admin = await context.Users.SingleOrDefaultAsync(x => x.Username == username);

            if (admin is null)
            {
                var salt = RandomNumberGenerator.GetBytes(32);
                admin = new ApplicationUser
                {
                    Username = username,
                    FullName = configuration["SeedAdmin:FullName"] ?? "System Administrator",
                    Role = "ADMINISTRATOR",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    PasswordSalt = salt,
                    PasswordHash = Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(password), salt, 100000, HashAlgorithmName.SHA256, 64)
                };
                context.Users.Add(admin);
                await context.SaveChangesAsync();
            }
            else if (configuration.GetValue<bool>("SeedAdmin:ResetPasswordOnce"))
            {
                var salt = RandomNumberGenerator.GetBytes(32);
                admin.PasswordSalt = salt;
                admin.PasswordHash = Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(password), salt, 100000, HashAlgorithmName.SHA256, 64);
                admin.IsActive = true;
                await context.SaveChangesAsync();
            }

            // Create optional development accounts only when they do not exist.
            // Existing users and passwords are never overwritten.
            foreach (var account in configuration.GetSection("SeedUsers").GetChildren())
            {
                var seedUsername = account["Username"]?.Trim();
                var seedPassword = account["Password"];
                var seedRole = account["Role"]?.Trim().ToUpperInvariant();
                if (string.IsNullOrWhiteSpace(seedUsername) || string.IsNullOrWhiteSpace(seedPassword) || string.IsNullOrWhiteSpace(seedRole)) continue;
                if (await context.Users.AnyAsync(x => x.Username == seedUsername)) continue;

                var seedSalt = RandomNumberGenerator.GetBytes(32);
                context.Users.Add(new ApplicationUser
                {
                    Username = seedUsername,
                    FullName = account["FullName"] ?? seedUsername,
                    Role = seedRole,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    PasswordSalt = seedSalt,
                    PasswordHash = Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(seedPassword), seedSalt, 100000, HashAlgorithmName.SHA256, 64)
                });
            }
            await context.SaveChangesAsync();
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Existing PISMS database initialization failed.");
            if (configuration.GetValue<bool>("Database:FailFast")) throw;
        }
    }
}