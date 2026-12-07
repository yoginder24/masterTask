using MasterTask.Application.Common.Models;
using MasterTask.Application.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace MasterTask.Infrastructure.Identity;

public sealed class RoleManagementService : IRoleManagementService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public RoleManagementService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<Result> AssignRoleAsync(
        Guid userId,
        string role,
        CancellationToken cancellationToken = default)
    {
        if (!IsApplicationRole(role))
            return Result.Failure("Only Admin and User application roles are supported.");

        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            return Result.Failure("User not found.");

        if (await _userManager.IsInRoleAsync(user, role))
            return Result.Success();

        var result = await _userManager.AddToRoleAsync(user, role);
        return result.Succeeded
            ? Result.Success()
            : Result.Failure(string.Join("; ", result.Errors.Select(error => error.Description)));
    }

    public async Task<Result> RemoveRoleAsync(
        Guid userId,
        string role,
        CancellationToken cancellationToken = default)
    {
        if (!IsApplicationRole(role))
            return Result.Failure("Only Admin and User application roles are supported.");

        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            return Result.Failure("User not found.");

        if (role == IdentityRoles.Admin)
        {
            var administrators = await _userManager.GetUsersInRoleAsync(IdentityRoles.Admin);
            if (administrators.Count == 1 && administrators.Any(admin => admin.Id == userId))
                return Result.Failure("Cannot remove the final administrator from the application.");
        }

        var result = await _userManager.RemoveFromRoleAsync(user, role);
        return result.Succeeded
            ? Result.Success()
            : Result.Failure(string.Join("; ", result.Errors.Select(error => error.Description)));
    }

    private static bool IsApplicationRole(string role)
    {
        return role.Equals(IdentityRoles.Admin, StringComparison.OrdinalIgnoreCase)
            || role.Equals(IdentityRoles.User, StringComparison.OrdinalIgnoreCase);
    }
}
