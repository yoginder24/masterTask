using MasterTask.Application.Interfaces;
using MasterTask.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace MasterTask.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = IdentityRoles.Admin)]
public sealed class AdminController : ControllerBase
{
    private readonly IRoleManagementService _roleManagementService;
    private readonly UserManager<ApplicationUser> _userManager;

    public AdminController(
        IRoleManagementService roleManagementService,
        UserManager<ApplicationUser> userManager)
    {
        _roleManagementService = roleManagementService;
        _userManager = userManager;
    }

    [HttpGet("dashboard")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Dashboard(CancellationToken cancellationToken)
    {
        var users = await _userManager.GetUsersInRoleAsync(IdentityRoles.User);
        var administrators = await _userManager.GetUsersInRoleAsync(IdentityRoles.Admin);

        return Ok(new
        {
            UserCount = users.Count,
            AdministratorCount = administrators.Count,
            Status = "Operational"
        });
    }

    [HttpPost("users/{userId:guid}/roles/{role}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> AssignRole(
        Guid userId,
        string role,
        CancellationToken cancellationToken)
    {
        var result = await _roleManagementService.AssignRoleAsync(
            userId,
            role,
            cancellationToken);

        return result.IsSuccess
            ? Ok(new { userId, role, assigned = true })
            : BadRequest(new { message = result.Error });
    }

    [HttpDelete("users/{userId:guid}/roles/{role}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> RemoveRole(
        Guid userId,
        string role,
        CancellationToken cancellationToken)
    {
        var result = await _roleManagementService.RemoveRoleAsync(
            userId,
            role,
            cancellationToken);

        return result.IsSuccess
            ? Ok(new { userId, role, assigned = false })
            : BadRequest(new { message = result.Error });
    }
}
