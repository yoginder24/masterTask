using MasterTask.Domain.Enums;

namespace MasterTask.Application.DTOs.Tasks;

public class TaskResponseDto
{
    public Guid Id { get; set; }

    public Guid ProjectId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public MasterTask.Domain.Enums.TaskStatus Status { get; set; }

    public TaskPriority Priority { get; set; }

    public Guid CreatedById { get; set; }

    public Guid? AssigneeId { get; set; }

    public DateTime? DueDate { get; set; }
}