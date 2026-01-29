using TaskManagementAPI.DTOs;
using TaskManagementAPI.DTOs.Task;
using TaskManagementAPI.Entities;

namespace TaskManagementAPI.Repositories.Interfaces
{
    public interface ITaskRepository : IGenericRepository<TaskItem>
    {
        Task<TaskItem?> GetTaskWithDetailsAsync(int id);
        Task<PagedResponse<TaskItem>> GetTasksAsync(TaskQueryParameters parameters, int userId, bool isAdmin);
        Task<IEnumerable<TaskItem>> GetProjectTasksAsync(int projectId);
        Task<IEnumerable<TaskItem>> GetUserTasksAsync(int userId);
        Task<Dictionary<string, int>> GetTaskStatisticsAsync(int? projectId = null, int? userId = null);
    }
}
