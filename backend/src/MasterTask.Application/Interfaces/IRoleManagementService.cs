using MasterTask.Application.Common.Models;

namespace MasterTask.Application.Interfaces;

public interface IRoleManagementService
{
    Task<Result> AssignRoleAsync(Guid userId, string role, CancellationToken cancellationToken = default);

    Task<Result> RemoveRoleAsync(Guid userId, string role, CancellationToken cancellationToken = default);
}
