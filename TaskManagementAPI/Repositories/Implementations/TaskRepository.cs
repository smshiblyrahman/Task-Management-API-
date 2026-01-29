using Microsoft.EntityFrameworkCore;
using TaskManagementAPI.Data;
using TaskManagementAPI.DTOs;
using TaskManagementAPI.DTOs.Task;
using TaskManagementAPI.Entities;
using TaskManagementAPI.Enums;
using TaskManagementAPI.Repositories.Interfaces;

namespace TaskManagementAPI.Repositories.Implementations
{
    public class TaskRepository : GenericRepository<TaskItem>, ITaskRepository
    {
        public TaskRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<TaskItem?> GetTaskWithDetailsAsync(int id)
        {
            return await _dbSet
                .Include(t => t.Project)
                .Include(t => t.Assignee)
                .Include(t => t.CreatedBy)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<PagedResponse<TaskItem>> GetTasksAsync(
            TaskQueryParameters parameters, int userId, bool isAdmin)
        {
            var query = _dbSet
                .Include(t => t.Project)
                .Include(t => t.Assignee)
                .Include(t => t.CreatedBy)
                .AsQueryable();

            // Non-admin users can only see tasks from their projects
            if (!isAdmin)
            {
                query = query.Where(t => 
                    t.Project.OwnerId == userId || 
                    t.Project.Members.Any(m => m.Id == userId) ||
                    t.AssigneeId == userId ||
                    t.CreatedById == userId);
            }

            // Search
            if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            {
                var searchTerm = parameters.SearchTerm.ToLower();
                query = query.Where(t => 
                    t.Title.ToLower().Contains(searchTerm) ||
                    t.Description.ToLower().Contains(searchTerm));
            }

            // Filters
            if (parameters.Status.HasValue)
            {
                query = query.Where(t => t.Status == parameters.Status.Value);
            }

            if (parameters.Priority.HasValue)
            {
                query = query.Where(t => t.Priority == parameters.Priority.Value);
            }

            if (parameters.ProjectId.HasValue)
            {
                query = query.Where(t => t.ProjectId == parameters.ProjectId.Value);
            }

            if (parameters.AssigneeId.HasValue)
            {
                query = query.Where(t => t.AssigneeId == parameters.AssigneeId.Value);
            }

            if (parameters.DueDateFrom.HasValue)
            {
                query = query.Where(t => t.DueDate >= parameters.DueDateFrom.Value);
            }

            if (parameters.DueDateTo.HasValue)
            {
                query = query.Where(t => t.DueDate <= parameters.DueDateTo.Value);
            }

            if (parameters.IsOverdue.HasValue && parameters.IsOverdue.Value)
            {
                query = query.Where(t => 
                    t.DueDate < DateTime.UtcNow && 
                    t.Status != TaskItemStatus.Completed);
            }

            // Sorting
            query = parameters.SortBy?.ToLower() switch
            {
                "title" => parameters.SortDescending 
                    ? query.OrderByDescending(t => t.Title) 
                    : query.OrderBy(t => t.Title),
                "duedate" => parameters.SortDescending 
                    ? query.OrderByDescending(t => t.DueDate) 
                    : query.OrderBy(t => t.DueDate),
                "priority" => parameters.SortDescending 
                    ? query.OrderByDescending(t => t.Priority) 
                    : query.OrderBy(t => t.Priority),
                "status" => parameters.SortDescending 
                    ? query.OrderByDescending(t => t.Status) 
                    : query.OrderBy(t => t.Status),
                _ => query.OrderByDescending(t => t.CreatedAt)
            };

            var totalRecords = await query.CountAsync();
            var tasks = await query
                .Skip((parameters.PageNumber - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync();

            return new PagedResponse<TaskItem>(tasks, totalRecords, parameters.PageNumber, parameters.PageSize);
        }

        public async Task<IEnumerable<TaskItem>> GetProjectTasksAsync(int projectId)
        {
            return await _dbSet
                .Include(t => t.Assignee)
                .Where(t => t.ProjectId == projectId)
                .OrderBy(t => t.Priority)
                .ToListAsync();
        }

        public async Task<IEnumerable<TaskItem>> GetUserTasksAsync(int userId)
        {
            return await _dbSet
                .Include(t => t.Project)
                .Where(t => t.AssigneeId == userId)
                .OrderBy(t => t.DueDate)
                .ToListAsync();
        }

        public async Task<Dictionary<string, int>> GetTaskStatisticsAsync(int? projectId = null, int? userId = null)
        {
            var query = _dbSet.AsQueryable();

            if (projectId.HasValue)
            {
                query = query.Where(t => t.ProjectId == projectId.Value);
            }

            if (userId.HasValue)
            {
                query = query.Where(t => t.AssigneeId == userId.Value);
            }

            var stats = new Dictionary<string, int>
            {
                ["Total"] = await query.CountAsync(),
                ["Todo"] = await query.CountAsync(t => t.Status == TaskItemStatus.Todo),
                ["InProgress"] = await query.CountAsync(t => t.Status == TaskItemStatus.InProgress),
                ["InReview"] = await query.CountAsync(t => t.Status == TaskItemStatus.InReview),
                ["Completed"] = await query.CountAsync(t => t.Status == TaskItemStatus.Completed),
                ["Overdue"] = await query.CountAsync(t => 
                    t.DueDate < DateTime.UtcNow && t.Status != TaskItemStatus.Completed)
            };

            return stats;
        }
    }
}
