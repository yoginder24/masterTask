using MasterTask.Domain.Common;

namespace MasterTask.Domain.Entities;

public class Project : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public Guid OwnerId { get; set; }

    public bool IsArchived { get; set; } = false;
}