using ASP.NET_16_TaskFlow_with_ownership.DTOs.TaskItems_DTOs;
using ASP.NET_16_TaskFlow_with_ownership.Common;
using ASP.NET_16_TaskFlow_with_ownership.DTOs;


namespace ASP.NET_16_TaskFlow_with_ownership.Services.Interfaces;

public interface ITaskItemService
{

    Task<IEnumerable<TaskItemResponseDto>> GetAllAsync();
    Task<IEnumerable<TaskItemResponseDto>> GetByProjectIdAsync(int projectId);
    Task<TaskItemResponseDto?> GetByIdAsync(int id);
    Task<TaskItemResponseDto> CreateAsync(CreateTaskItemDto createTaskItem);
    Task<TaskItemResponseDto?> UpdateAsync(int id, UpdateTaskItemDto updateTaskItem);
    Task<bool> DeleteAsync(int id);
    Task<PagedResult<TaskItemResponseDto>> GetPagedAsync(TaskItemQueryParams queryParams);
}
