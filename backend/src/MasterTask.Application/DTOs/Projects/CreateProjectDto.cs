namespace MasterTask.Application.DTOs.Projects;

public class CreateProjectDto
{
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }
}
