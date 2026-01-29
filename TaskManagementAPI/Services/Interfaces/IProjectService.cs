using TaskManagementAPI.DTOs;
using TaskManagementAPI.DTOs.Project;

namespace TaskManagementAPI.Services.Interfaces
{
    public interface IProjectService
    {
        Task<ProjectDto?> GetByIdAsync(int id, int userId, bool isAdmin);
        Task<ProjectDetailDto?> GetDetailsByIdAsync(int id, int userId, bool isAdmin);
        Task<PagedResponse<ProjectDto>> GetProjectsAsync(ProjectQueryParameters parameters, int userId, bool isAdmin);
        Task<ProjectDto?> CreateAsync(CreateProjectDto dto, int ownerId);
        Task<ProjectDto?> UpdateAsync(int id, UpdateProjectDto dto, int userId, bool isAdmin);
        Task<bool> DeleteAsync(int id, int userId, bool isAdmin);
        Task<bool> AddMemberAsync(int projectId, int memberId, int userId, bool isAdmin);
        Task<bool> RemoveMemberAsync(int projectId, int memberId, int userId, bool isAdmin);
    }
}
