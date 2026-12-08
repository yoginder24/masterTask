using MasterTask.Infrastructure.Persistence;
using MasterTask.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MasterTask.Application.Interfaces;

namespace MasterTask.Infrastructure;

/// <summary>
/// Registers Infrastructure services (database access) with the dependency injection container.
/// </summary>
public static class DependencyInjection
{
    private const string ConnectionStringName = "MasterTaskDb";

    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(ConnectionStringName);

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                $"Connection string '{ConnectionStringName}' is missing or empty. " +
                "Set it in user secrets for development or as an environment variable in production.");
        }


        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IRoleManagementService, RoleManagementService>();

        services.AddDbContext<MasterTaskDbContext>(options =>
            options.UseSqlServer(
                connectionString,
                sqlOptions => sqlOptions.EnableRetryOnFailure()));
        services.AddScoped<IApplicationDbContext>(provider =>
            provider.GetRequiredService<MasterTaskDbContext>());
        services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<JwtTokenService>();

        services.Configure<JwtSettings>(
        configuration.GetSection(JwtSettings.SectionName));

        services.AddOptions<JwtSettings>()
            .Bind(configuration.GetSection(JwtSettings.SectionName))
            .Validate(settings =>
                !string.IsNullOrWhiteSpace(settings.Issuer) &&
                !string.IsNullOrWhiteSpace(settings.Audience) &&
                !string.IsNullOrWhiteSpace(settings.Key) &&
                settings.Key.Length >= 64 &&
                settings.AccessTokenExpirationMinutes > 0 &&
                settings.RefreshTokenExpirationDays > 0,
                "JWT configuration is invalid.")
            .ValidateOnStart();

        services
            .AddIdentityCore<ApplicationUser>(options =>
            {
                options.User.RequireUniqueEmail = true;

                options.Password.RequiredLength = 12;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;

                options.Lockout.AllowedForNewUsers = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            })
            .AddRoles<IdentityRole<Guid>>()
           .AddEntityFrameworkStores<MasterTaskDbContext>()
            .AddSignInManager()
           .AddDefaultTokenProviders();


        return services;
    }
}
