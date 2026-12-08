using MasterTask.Application.Common.Models;
using MasterTask.Application.DTOs.Projects;
using MasterTask.Application.Interfaces;
using MasterTask.Domain.Entities;
using MasterTask.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace MasterTask.Infrastructure.Persistence;

public sealed class ProjectService : IProjectService
{
    private readonly MasterTaskDbContext _dbContext;

    public ProjectService(MasterTaskDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Result<ProjectResponseDto>> CreateAsync(
        Guid userId,
        CreateProjectDto request,
        CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
            return Result<ProjectResponseDto>.Failure("Authenticated user is invalid.");

        var validationError = Validate(request.Name, request.Description);
        if (validationError is not null)
            return Result<ProjectResponseDto>.Failure(validationError);

        await using var transaction = await _dbContext.Database
            .BeginTransactionAsync(cancellationToken);

        var project = new Project
        {
            Name = request.Name.Trim(),
            Description = NormalizeDescription(request.Description),
            OwnerId = userId
        };

        var membership = new ProjectMember
        {
            ProjectId = project.Id,
            UserId = userId,
            Role = ProjectRole.Owner,
            JoinedAt = DateTime.UtcNow
        };

        _dbContext.Projects.Add(project);
        _dbContext.ProjectMembers.Add(membership);

        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return Result<ProjectResponseDto>.Success(Map(project));
    }

    public async Task<Result<IReadOnlyList<ProjectResponseDto>>> GetAllAsync(
        Guid userId,
        bool isGlobalAdmin,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Project> query = _dbContext.Projects.AsNoTracking();

        if (!isGlobalAdmin)
        {
            query = query.Where(project =>
                _dbContext.ProjectMembers.Any(member =>
                    member.ProjectId == project.Id && member.UserId == userId));
        }

        var projects = await query
            .OrderByDescending(project => project.CreatedAt)
            .Select(project => new ProjectResponseDto
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                OwnerId = project.OwnerId,
                CreatedAt = project.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<ProjectResponseDto>>.Success(projects);
    }

    public async Task<Result<ProjectResponseDto>> GetByIdAsync(
        Guid id,
        Guid userId,
        bool isGlobalAdmin,
        CancellationToken cancellationToken = default)
    {
        if (id == Guid.Empty)
            return Result<ProjectResponseDto>.Failure("Project id is invalid.");

        var project = await _dbContext.Projects
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (project is null)
            return Result<ProjectResponseDto>.Failure("Project not found.");

        if (!isGlobalAdmin)
        {
            var isMember = await _dbContext.ProjectMembers
                .AsNoTracking()
                .AnyAsync(member => member.ProjectId == id && member.UserId == userId,
                    cancellationToken);

            if (!isMember)
                return Result<ProjectResponseDto>.Failure("You do not have permission to view this project.");
        }

        return Result<ProjectResponseDto>.Success(Map(project));
    }

    public async Task<Result<ProjectResponseDto>> UpdateAsync(
        Guid id,
        Guid userId,
        bool isGlobalAdmin,
        UpdateProjectDto request,
        CancellationToken cancellationToken = default)
    {
        if (id == Guid.Empty)
            return Result<ProjectResponseDto>.Failure("Project id is invalid.");

        var validationError = Validate(request.Name, request.Description);
        if (validationError is not null)
            return Result<ProjectResponseDto>.Failure(validationError);

        var project = await _dbContext.Projects
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (project is null)
            return Result<ProjectResponseDto>.Failure("Project not found.");

        if (!isGlobalAdmin)
        {
            var membership = await _dbContext.ProjectMembers
                .AsNoTracking()
                .FirstOrDefaultAsync(member =>
                    member.ProjectId == id && member.UserId == userId,
                    cancellationToken);

            var canUpdate = membership is not null &&
                (membership.Role == ProjectRole.Owner || membership.Role == ProjectRole.Admin);

            if (!canUpdate)
                return Result<ProjectResponseDto>.Failure("You do not have permission to update this project.");
        }

        project.Name = request.Name.Trim();
        project.Description = NormalizeDescription(request.Description);
        project.UpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<ProjectResponseDto>.Success(Map(project));
    }

    public async Task<Result> DeleteAsync(
        Guid id,
        Guid userId,
        bool isGlobalAdmin,
        CancellationToken cancellationToken = default)
    {
        if (id == Guid.Empty)
            return Result.Failure("Project id is invalid.");

        var project = await _dbContext.Projects
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (project is null)
            return Result.Failure("Project not found.");

        if (!isGlobalAdmin)
        {
            var membership = await _dbContext.ProjectMembers
                .AsNoTracking()
                .FirstOrDefaultAsync(member =>
                    member.ProjectId == id && member.UserId == userId,
                    cancellationToken);

            if (membership is null || membership.Role != ProjectRole.Owner)
                return Result.Failure("You do not have permission to delete this project.");
        }

        await using var transaction = await _dbContext.Database
            .BeginTransactionAsync(cancellationToken);

        _dbContext.Projects.Remove(project);
        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return Result.Success();
    }

    private static string? Validate(string name, string? description)
    {
        if (string.IsNullOrWhiteSpace(name))
            return "Project name is required.";

        if (name.Trim().Length > 150)
            return "Project name must be 150 characters or fewer.";

        if (description?.Length > 1000)
            return "Project description must be 1000 characters or fewer.";

        return null;
    }

    private static string? NormalizeDescription(string? description)
    {
        return string.IsNullOrWhiteSpace(description)
            ? null
            : description.Trim();
    }

    private static ProjectResponseDto Map(Project project)
    {
        return new ProjectResponseDto
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            OwnerId = project.OwnerId,
            CreatedAt = project.CreatedAt
        };
    }
}
