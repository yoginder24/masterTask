using MasterTask.Domain.Enums;

namespace MasterTask.Application.DTOs.Tasks;

public class UpdateTaskDto
{
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public MasterTask.Domain.Enums.TaskStatus Status { get; set; } = MasterTask.Domain.Enums.TaskStatus.Todo;

    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    public Guid? AssigneeId { get; set; }

    public DateTime? DueDate { get; set; }
}