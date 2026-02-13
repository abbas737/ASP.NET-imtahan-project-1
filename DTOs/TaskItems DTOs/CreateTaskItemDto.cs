using ASP.NET_16_TaskFlow_with_ownership.Models;

namespace ASP.NET_16_TaskFlow_with_ownership.DTOs.TaskItems_DTOs;

public class CreateTaskItemDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TaskPriority Priority { get; set; }
    public int ProjectId { get; set; }
}
