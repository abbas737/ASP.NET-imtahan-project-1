namespace ASP.NET_16_TaskFlow_with_ownership.DTOs.TaskItems_DTOs;
using ASP.NET_16_TaskFlow_with_ownership.Models;

public class UpdateTaskItemDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TaskPriority Priority { get; set; }
    public TaskStatus Status { get; set; }
}
