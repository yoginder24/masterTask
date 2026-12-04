namespace MasterTask.Application.DTOs.Comments;

public class CreateCommentDto
{
    public Guid TaskItemId { get; set; }

    public string Content { get; set; } = string.Empty;
}