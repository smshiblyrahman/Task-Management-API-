using TaskManagementAPI.DTOs;
using TaskManagementAPI.DTOs.Project;
using TaskManagementAPI.Entities;

namespace TaskManagementAPI.Repositories.Interfaces
{
    public interface IProjectRepository : IGenericRepository<Project>
    {
        Task<Project?> GetProjectWithDetailsAsync(int id);
        Task<PagedResponse<Project>> GetProjectsAsync(ProjectQueryParameters parameters, int userId, bool isAdmin);
        Task<IEnumerable<Project>> GetUserProjectsAsync(int userId);
        Task AddMemberAsync(int projectId, int userId);
        Task RemoveMemberAsync(int projectId, int userId);
        Task<bool> IsUserMemberAsync(int projectId, int userId);
    }
}
