using MasterTask.Domain.Common;
using MasterTask.Domain.Enums;

namespace MasterTask.Domain.Entities;

public class TaskItem : BaseEntity
{
    public Guid ProjectId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public MasterTask.Domain.Enums.TaskStatus Status { get; set; } = MasterTask.Domain.Enums.TaskStatus.Todo;

    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    public Guid CreatedById { get; set; }

    public Guid? AssigneeId { get; set; }

    public DateTime? DueDate { get; set; }
}