using MasterTask.Domain.Common;

namespace MasterTask.Domain.Entities;

public class Comment : BaseEntity
{
    public Guid TaskItemId { get; set; }

    public Guid UserId { get; set; }

    public string Content { get; set; } = string.Empty;
}