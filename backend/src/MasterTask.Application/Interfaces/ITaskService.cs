using MasterTask.Application.Common.Models;
using MasterTask.Application.DTOs.Tasks;

namespace MasterTask.Application.Interfaces;

public interface ITaskService
{
    Task<Result<TaskResponseDto>> CreateAsync(
        CreateTaskDto request,
        CancellationToken cancellationToken = default);

    Task<Result<TaskResponseDto>> UpdateAsync(
        Guid id,
        UpdateTaskDto request,
        CancellationToken cancellationToken = default);

    Task<Result<TaskResponseDto>> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<Result> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}