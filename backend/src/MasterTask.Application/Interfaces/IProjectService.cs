using MasterTask.Application.Common.Models;
using MasterTask.Application.DTOs.Projects;

namespace MasterTask.Application.Interfaces;

public interface IProjectService
{
    Task<Result<ProjectResponseDto>> CreateAsync(
        CreateProjectDto request,
        CancellationToken cancellationToken = default);

    Task<Result<ProjectResponseDto>> UpdateAsync(
        Guid id,
        UpdateProjectDto request,
        CancellationToken cancellationToken = default);

    Task<Result<ProjectResponseDto>> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<Result> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}