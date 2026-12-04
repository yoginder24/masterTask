namespace MasterTask.Application.DTOs.Comments;

public class CommentResponseDto
{
    public Guid Id { get; set; }

    public Guid TaskItemId { get; set; }

    public Guid UserId { get; set; }

    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}