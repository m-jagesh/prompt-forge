using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PromptVault.Application.Interfaces;
using PromptVault.Domain.Entities;

namespace PromptVault.Infrastructure.Persistence.Seed;

/// <summary>
/// Seeds admin roles and initial admin user for the application.
/// AUTH_MIGRATION Phase 3+: Migrated to use IUserService and Users table (Auth0Users DbSet)
/// No longer depends on ASP.NET Identity UserManager or RoleManager
/// </summary>
public static class AdminSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var scopeFactory = services.GetRequiredService<IServiceScopeFactory>();
        using var scope = scopeFactory.CreateScope();

        var userService = scope.ServiceProvider.GetRequiredService<IUserService>();
        var context = scope.ServiceProvider.GetRequiredService<PromptVaultDbContext>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var loggerFactory = scope.ServiceProvider.GetRequiredService<ILoggerFactory>();
        var logger = loggerFactory.CreateLogger("AdminSeeder");

        // Note: Roles are now stored in User.Roles field (comma-separated)
        // No separate role table needed
        logger.LogInformation("Role seeding skipped - roles stored in User.Roles field");

        // Seed initial admin user from configuration
        logger.LogInformation("Starting initial admin user seeding");
        var adminEmail = configuration["AdminSettings:InitialAdminEmail"];
        var adminPassword = configuration["AdminSettings:InitialAdminPassword"];

        if (string.IsNullOrWhiteSpace(adminEmail))
        {
            logger.LogWarning(
                "Initial admin email not configured in AdminSettings. Skipping admin user creation. "
                    + "Set AdminSettings:InitialAdminEmail in appsettings or environment variables."
            );
            return;
        }

        // Note: Password is no longer used - Auth0 handles authentication
        // AdminPassword config is kept for backward compatibility but ignored
        // CS-41237: Admin password IS now used for local admin login
        if (string.IsNullOrWhiteSpace(adminPassword))
        {
            logger.LogWarning(
                "AdminSettings:InitialAdminPassword is not configured. "
                    + "Admin user will only be able to log in via Auth0. "
                    + "Set AdminSettings:InitialAdminPassword to enable local admin login."
            );
        }

        logger.LogInformation(
            "Admin credentials found in configuration for email: {AdminEmail}",
            adminEmail
        );

        // Check if admin user already exists by email
        var admin = await context.Auth0Users
            .FirstOrDefaultAsync(u => u.Email == adminEmail);

        if (admin == null)
        {
            logger.LogInformation(
                "Creating initial admin user with email: {AdminEmail}",
                adminEmail
            );

            // Create a synthetic Auth0SubjectId for seeded admin
            // In production, admin must log in via Auth0 to get real Auth0 subject ID
            var syntheticAuth0Sub = $"seed|admin|{Guid.NewGuid()}";

            // CS-41237: Hash password for local admin login
            string? passwordHash = null;
            if (!string.IsNullOrWhiteSpace(adminPassword))
            {
                var passwordHasher = new PasswordHasher<User>();
                passwordHash = passwordHasher.HashPassword(null!, adminPassword);
                logger.LogInformation("Admin password hash generated for local login");
            }

            admin = new User
            {
                Id = Guid.NewGuid().ToString(),
                Auth0SubjectId = syntheticAuth0Sub,
                DisplayName = adminEmail.Split('@')[0],
                UserName = adminEmail,
                NormalizedUserName = adminEmail.ToUpperInvariant(),
                Email = adminEmail,
                EmailConfirmed = true,
                Roles = "Admin", // Assign Admin role (not User role)
                PasswordHash = passwordHash, // CS-41237: Store password hash
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                EmailVerifiedAt = DateTime.UtcNow
            };

            context.Auth0Users.Add(admin);
            await context.SaveChangesAsync();

            logger.LogInformation(
                "Successfully created initial admin user {AdminEmail} with Admin role (synthetic Auth0 ID: {Auth0SubjectId})",
                adminEmail,
                syntheticAuth0Sub
            );

            if (passwordHash != null)
            {
                logger.LogInformation(
                    "Admin user {AdminEmail} can now log in via /admin/login endpoint",
                    adminEmail
                );
            }
            else
            {
                logger.LogInformation(
                    "Admin user must log in via Auth0 to link real Auth0 account. Synthetic ID will be replaced on first Auth0 login."
                );
            }
        }
        else
        {
            logger.LogInformation(
                "Admin user {AdminEmail} already exists (ID: {UserId}), ensuring correct role assignment",
                adminEmail,
                admin.Id
            );

            var currentRoles = admin.GetRoles();

            // Ensure existing admin has Admin role
            if (!currentRoles.Contains("Admin"))
            {
                await userService.AddRoleAsync(admin.Id, "Admin");
                logger.LogInformation("Added Admin role to existing user {AdminEmail}", adminEmail);
            }
            else
            {
                logger.LogInformation(
                    "Admin user {AdminEmail} already has Admin role",
                    adminEmail
                );
            }

            // Remove User role if present (admins don't need User role)
            if (currentRoles.Contains("User"))
            {
                await userService.RemoveRoleAsync(admin.Id, "User");
                logger.LogInformation(
                    "Removed User role from admin user {AdminEmail} (admins don't need User role)",
                    adminEmail
                );
            }
        }
    }
}
