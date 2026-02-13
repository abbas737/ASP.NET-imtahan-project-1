using ASP.NET_16_TaskFlow_with_ownership.DTOs.Project_DTOs;
using ASP.NET_16_TaskFlow_with_ownership.Models;



namespace ASP.NET_16_TaskFlow_with_ownership.Services.Interfaces;

public interface IProjectService
{
    Task<IEnumerable<ProjectResponseDto>> GetAllForUserAsync(
        string userId, IList<string> roles);
    Task<ProjectResponseDto?> GetByIdAsync(int id);
    Task<Project?> GetProjectEntityAsync(int id);
    Task<ProjectResponseDto> CreateAsync(CreateProjectDto createprojectDto, string ownerId);
    Task<ProjectResponseDto?> UpdateAsync(int id, UpdateProjectDto updateprojectDto);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<ProjectMemberResponseDto>> GetMembersAsync(int projectId);
    Task<IEnumerable<AvailableUserDto>> GetAvailableUserAsync(int projectId);
    Task<bool> AddMemberAsync(int projectId, string userIdOrEmail);
    Task<bool> RemoveMemberAsync(int projectId, string userId);
  
}
