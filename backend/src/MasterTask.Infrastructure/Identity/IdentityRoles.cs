using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MasterTask.Infrastructure.Identity;

public static class IdentityRoles
{
    public const string Admin = "Admin";
    public const string User = "User";

    public static async Task SeedAsync(
        IServiceProvider services,
        IConfiguration configuration)
    {
        using var scope = services.CreateScope();

        var roleManager = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        foreach (var roleName in new[] { Admin, User })
        {
            if (await roleManager.RoleExistsAsync(roleName))
                continue;

            var result = await roleManager.CreateAsync(
                new IdentityRole<Guid>(roleName));

            if (!result.Succeeded)
            {
                var errors = string.Join(
                    "; ",
                    result.Errors.Select(error => error.Description));

                throw new InvalidOperationException(
                    $"Failed to create role '{roleName}': {errors}");
            }
        }

        // Safe, idempotent migration for users registered before role assignment.
        // Users never receive an elevated role through this process.
        var users = await userManager.Users.ToListAsync();
        foreach (var user in users)
        {
            var roles = await userManager.GetRolesAsync(user);
            if (roles.Count == 0)
            {
                var roleResult = await userManager.AddToRoleAsync(user, User);
                if (!roleResult.Succeeded)
                {
                    var errors = string.Join("; ", roleResult.Errors.Select(error => error.Description));
                    throw new InvalidOperationException(
                        $"Failed to assign the default '{User}' role to user '{user.Id}': {errors}");
                }
            }
        }

        // Explicit, operational bootstrap only. Disabled by default and never grants
        // Admin based on public registration input or credentials in appsettings.
        var provisioningEnabled = configuration
            .GetValue<bool>("AdminProvisioning:Enabled");
        var bootstrapEmail = configuration
            ["AdminProvisioning:Email"]?.Trim();

        if (provisioningEnabled && !string.IsNullOrWhiteSpace(bootstrapEmail))
        {
            var bootstrapUser = await userManager.FindByEmailAsync(bootstrapEmail);
            if (bootstrapUser is not null)
            {
                var result = await userManager.AddToRoleAsync(bootstrapUser, Admin);
                if (!result.Succeeded)
                {
                    var errors = string.Join("; ", result.Errors.Select(error => error.Description));
                    throw new InvalidOperationException(
                        $"Failed to provision the bootstrap administrator: {errors}");
                }
            }
        }
    }
}
