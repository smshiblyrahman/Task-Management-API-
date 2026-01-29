using TaskManagementAPI.DTOs;
using TaskManagementAPI.DTOs.Task;

namespace TaskManagementAPI.Services.Interfaces
{
    public interface ITaskService
    {
        Task<TaskDto?> GetByIdAsync(int id, int userId, bool isAdmin);
        Task<PagedResponse<TaskDto>> GetTasksAsync(TaskQueryParameters parameters, int userId, bool isAdmin);
        Task<TaskDto?> CreateAsync(CreateTaskDto dto, int createdById);
        Task<TaskDto?> UpdateAsync(int id, UpdateTaskDto dto, int userId, bool isAdmin);
        Task<bool> DeleteAsync(int id, int userId, bool isAdmin);
        Task<TaskDto?> UpdateStatusAsync(int id, string status, int userId, bool isAdmin);
        Task<Dictionary<string, int>> GetStatisticsAsync(int? projectId, int? userId);
    }
}
