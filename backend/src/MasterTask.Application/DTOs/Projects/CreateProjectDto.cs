using System.ComponentModel.DataAnnotations;

namespace MasterTask.Application.DTOs.Projects;

public class CreateProjectDto
{
    [Required]
    [StringLength(150, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }
}
