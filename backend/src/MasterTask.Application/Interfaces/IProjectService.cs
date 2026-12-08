using MasterTask.Application.Common.Models;
using MasterTask.Application.DTOs.Projects;

namespace MasterTask.Application.Interfaces;

public interface IProjectService
{
    Task<Result<ProjectResponseDto>> CreateAsync(
        Guid userId,
        CreateProjectDto request,
        CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<ProjectResponseDto>>> GetAllAsync(
        Guid userId,
        bool isGlobalAdmin,
        CancellationToken cancellationToken = default);

    Task<Result<ProjectResponseDto>> UpdateAsync(
        Guid id,
        Guid userId,
        bool isGlobalAdmin,
        UpdateProjectDto request,
        CancellationToken cancellationToken = default);

    Task<Result<ProjectResponseDto>> GetByIdAsync(
        Guid id,
        Guid userId,
        bool isGlobalAdmin,
        CancellationToken cancellationToken = default);

    Task<Result> DeleteAsync(
        Guid id,
        Guid userId,
        bool isGlobalAdmin,
        CancellationToken cancellationToken = default);
}