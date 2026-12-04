using MasterTask.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MasterTask.Application.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Project> Projects { get; }

    DbSet<ProjectMember> ProjectMembers { get; }

    DbSet<TaskItem> Tasks { get; }

    DbSet<Comment> Comments { get; }

    Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default);
}