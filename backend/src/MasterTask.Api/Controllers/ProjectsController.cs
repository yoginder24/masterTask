using System.Security.Claims;
using MasterTask.Application.Common.Models;
using MasterTask.Application.DTOs.Projects;
using MasterTask.Application.Interfaces;
using MasterTask.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MasterTask.Api.Controllers;

[ApiController]
[Route("api/projects")]
[Authorize]
public sealed class ProjectsController : ControllerBase
{
    private readonly IProjectService _projectService;

    public ProjectsController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    /// <summary>Creates a project and assigns the authenticated user as owner.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ProjectResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Create(
        [FromBody] CreateProjectDto request,
        CancellationToken cancellationToken)
    {
        var userId = GetAuthenticatedUserId();
        if (userId is null)
            return Unauthorized(new { message = "Authenticated user id is missing." });

        var result = await _projectService.CreateAsync(
            userId.Value,
            request,
            cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(new { message = result.Error });

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Data!.Id },
            result.Data);
    }

    /// <summary>Gets projects accessible to the authenticated user.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ProjectResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var userId = GetAuthenticatedUserId();
        if (userId is null)
            return Unauthorized(new { message = "Authenticated user id is missing." });

        var result = await _projectService.GetAllAsync(
            userId.Value,
            User.IsInRole(IdentityRoles.Admin),
            cancellationToken);

        return result.IsSuccess
            ? Ok(result.Data)
            : BadRequest(new { message = result.Error });
    }

    /// <summary>Gets a project when the authenticated user is a member or global administrator.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ProjectResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var userId = GetAuthenticatedUserId();
        if (userId is null)
            return Unauthorized(new { message = "Authenticated user id is missing." });

        var result = await _projectService.GetByIdAsync(
            id,
            userId.Value,
            User.IsInRole(IdentityRoles.Admin),
            cancellationToken);

        return MapProjectResult(result);
    }

    /// <summary>Updates a project as owner, project admin, or global administrator.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ProjectResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateProjectDto request,
        CancellationToken cancellationToken)
    {
        var userId = GetAuthenticatedUserId();
        if (userId is null)
            return Unauthorized(new { message = "Authenticated user id is missing." });

        var result = await _projectService.UpdateAsync(
            id,
            userId.Value,
            User.IsInRole(IdentityRoles.Admin),
            request,
            cancellationToken);

        return MapProjectResult(result);
    }

    /// <summary>Deletes a project as owner or global administrator.</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        var userId = GetAuthenticatedUserId();
        if (userId is null)
            return Unauthorized(new { message = "Authenticated user id is missing." });

        var result = await _projectService.DeleteAsync(
            id,
            userId.Value,
            User.IsInRole(IdentityRoles.Admin),
            cancellationToken);

        if (result.IsSuccess)
            return NoContent();

        if (result.Error == "Project not found." || result.Error == "Project id is invalid.")
            return result.Error == "Project not found."
                ? NotFound(new { message = result.Error })
                : BadRequest(new { message = result.Error });

        return StatusCode(StatusCodes.Status403Forbidden, new { message = result.Error });
    }

    private Guid? GetAuthenticatedUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        return Guid.TryParse(value, out var userId) ? userId : null;
    }

    private IActionResult MapProjectResult(Result<ProjectResponseDto> result)
    {
        if (result.IsSuccess)
            return Ok(result.Data);

        if (result.Error == "Project not found." || result.Error == "Project id is invalid.")
            return result.Error == "Project not found."
                ? NotFound(new { message = result.Error })
                : BadRequest(new { message = result.Error });

        if (result.Error?.Contains("permission", StringComparison.OrdinalIgnoreCase) == true)
            return StatusCode(StatusCodes.Status403Forbidden, new { message = result.Error });

        return BadRequest(new { message = result.Error });
    }
}
