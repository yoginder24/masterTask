using MasterTask.Domain.Enums;

namespace MasterTask.Application.DTOs.Tasks;

public class CreateTaskDto
{
    public Guid ProjectId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    public Guid? AssigneeId { get; set; }

    public DateTime? DueDate { get; set; }
}