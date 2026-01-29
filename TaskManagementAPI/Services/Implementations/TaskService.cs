using AutoMapper;
using TaskManagementAPI.DTOs;
using TaskManagementAPI.DTOs.Task;
using TaskManagementAPI.Entities;
using TaskManagementAPI.Enums;
using TaskManagementAPI.Repositories.Interfaces;
using TaskManagementAPI.Services.Interfaces;

namespace TaskManagementAPI.Services.Implementations
{
    public class TaskService : ITaskService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<TaskService> _logger;

        public TaskService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<TaskService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<TaskDto?> GetByIdAsync(int id, int userId, bool isAdmin)
        {
            var task = await _unitOfWork.Tasks.GetTaskWithDetailsAsync(id);
            
            if (task == null)
            {
                return null;
            }

            // Check access
            if (!isAdmin && !await HasAccessToTask(task, userId))
            {
                return null;
            }

            return _mapper.Map<TaskDto>(task);
        }

        public async Task<PagedResponse<TaskDto>> GetTasksAsync(
            TaskQueryParameters parameters, int userId, bool isAdmin)
        {
            var pagedTasks = await _unitOfWork.Tasks.GetTasksAsync(parameters, userId, isAdmin);
            var taskDtos = _mapper.Map<List<TaskDto>>(pagedTasks.Data);
            
            return new PagedResponse<TaskDto>(
                taskDtos, 
                pagedTasks.TotalRecords, 
                pagedTasks.PageNumber, 
                pagedTasks.PageSize);
        }

        public async Task<TaskDto?> CreateAsync(CreateTaskDto dto, int createdById)
        {
            // Verify project exists and user has access
            var project = await _unitOfWork.Projects.GetByIdAsync(dto.ProjectId);
            if (project == null)
            {
                return null;
            }

            var task = new TaskItem
            {
                Title = dto.Title,
                Description = dto.Description,
                Priority = dto.Priority,
                DueDate = dto.DueDate,
                EstimatedHours = dto.EstimatedHours,
                ProjectId = dto.ProjectId,
                AssigneeId = dto.AssigneeId,
                CreatedById = createdById,
                Status = TaskItemStatus.Todo
            };

            await _unitOfWork.Tasks.AddAsync(task);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Task created: {TaskId} in project {ProjectId}", task.Id, dto.ProjectId);
            
            return await GetByIdAsync(task.Id, createdById, true);
        }

        public async Task<TaskDto?> UpdateAsync(int id, UpdateTaskDto dto, int userId, bool isAdmin)
        {
            var task = await _unitOfWork.Tasks.GetTaskWithDetailsAsync(id);
            
            if (task == null)
            {
                return null;
            }

            if (!isAdmin && !await HasAccessToTask(task, userId))
            {
                return null;
            }

            task.Title = dto.Title;
            task.Description = dto.Description;
            task.Status = dto.Status;
            task.Priority = dto.Priority;
            task.DueDate = dto.DueDate;
            task.EstimatedHours = dto.EstimatedHours;
            task.ActualHours = dto.ActualHours;
            task.AssigneeId = dto.AssigneeId;

            if (dto.Status == TaskItemStatus.Completed && task.CompletedAt == null)
            {
                task.CompletedAt = DateTime.UtcNow;
            }

            await _unitOfWork.Tasks.UpdateAsync(task);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Task updated: {TaskId}", id);
            return await GetByIdAsync(id, userId, isAdmin);
        }

        public async Task<bool> DeleteAsync(int id, int userId, bool isAdmin)
        {
            var task = await _unitOfWork.Tasks.GetTaskWithDetailsAsync(id);
            
            if (task == null)
            {
                return false;
            }

            if (!isAdmin && !await HasAccessToTask(task, userId))
            {
                return false;
            }

            // Soft delete
            task.IsDeleted = true;
            await _unitOfWork.Tasks.UpdateAsync(task);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Task deleted: {TaskId}", id);
            return true;
        }

        public async Task<TaskDto?> UpdateStatusAsync(int id, string status, int userId, bool isAdmin)
        {
            var task = await _unitOfWork.Tasks.GetTaskWithDetailsAsync(id);
            
            if (task == null)
            {
                return null;
            }

            if (!isAdmin && !await HasAccessToTask(task, userId))
            {
                return null;
            }

            if (!Enum.TryParse<TaskItemStatus>(status, true, out var taskStatus))
            {
                return null;
            }

            task.Status = taskStatus;
            
            if (taskStatus == TaskItemStatus.Completed)
            {
                task.CompletedAt = DateTime.UtcNow;
            }

            await _unitOfWork.Tasks.UpdateAsync(task);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Task status updated: {TaskId} to {Status}", id, status);
            return _mapper.Map<TaskDto>(task);
        }

        public async Task<Dictionary<string, int>> GetStatisticsAsync(int? projectId, int? userId)
        {
            return await _unitOfWork.Tasks.GetTaskStatisticsAsync(projectId, userId);
        }

        private async Task<bool> HasAccessToTask(TaskItem task, int userId)
        {
            // User has access if they are:
            // - The creator
            // - The assignee
            // - A member of the project
            return task.CreatedById == userId ||
                   task.AssigneeId == userId ||
                   await _unitOfWork.Projects.IsUserMemberAsync(task.ProjectId, userId);
        }
    }
}
