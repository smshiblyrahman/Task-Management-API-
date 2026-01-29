using Microsoft.EntityFrameworkCore;
using TaskManagementAPI.Data;
using TaskManagementAPI.DTOs;
using TaskManagementAPI.DTOs.Project;
using TaskManagementAPI.Entities;
using TaskManagementAPI.Repositories.Interfaces;

namespace TaskManagementAPI.Repositories.Implementations
{
    public class ProjectRepository : GenericRepository<Project>, IProjectRepository
    {
        public ProjectRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Project?> GetProjectWithDetailsAsync(int id)
        {
            return await _dbSet
                .Include(p => p.Owner)
                .Include(p => p.Members)
                .Include(p => p.Tasks)
                    .ThenInclude(t => t.Assignee)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<PagedResponse<Project>> GetProjectsAsync(
            ProjectQueryParameters parameters, int userId, bool isAdmin)
        {
            var query = _dbSet
                .Include(p => p.Owner)
                .Include(p => p.Tasks)
                .AsQueryable();

            // Non-admin users can only see their own projects
            if (!isAdmin)
            {
                query = query.Where(p => 
                    p.OwnerId == userId || 
                    p.Members.Any(m => m.Id == userId));
            }

            // Search
            if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            {
                var searchTerm = parameters.SearchTerm.ToLower();
                query = query.Where(p => 
                    p.Name.ToLower().Contains(searchTerm) ||
                    p.Description.ToLower().Contains(searchTerm));
            }

            // Filters
            if (parameters.IsCompleted.HasValue)
            {
                query = query.Where(p => p.IsCompleted == parameters.IsCompleted.Value);
            }

            if (parameters.OwnerId.HasValue)
            {
                query = query.Where(p => p.OwnerId == parameters.OwnerId.Value);
            }

            if (parameters.StartDateFrom.HasValue)
            {
                query = query.Where(p => p.StartDate >= parameters.StartDateFrom.Value);
            }

            if (parameters.StartDateTo.HasValue)
            {
                query = query.Where(p => p.StartDate <= parameters.StartDateTo.Value);
            }

            // Sorting
            query = parameters.SortBy?.ToLower() switch
            {
                "name" => parameters.SortDescending 
                    ? query.OrderByDescending(p => p.Name) 
                    : query.OrderBy(p => p.Name),
                "startdate" => parameters.SortDescending 
                    ? query.OrderByDescending(p => p.StartDate) 
                    : query.OrderBy(p => p.StartDate),
                "enddate" => parameters.SortDescending 
                    ? query.OrderByDescending(p => p.EndDate) 
                    : query.OrderBy(p => p.EndDate),
                _ => query.OrderByDescending(p => p.CreatedAt)
            };

            var totalRecords = await query.CountAsync();
            var projects = await query
                .Skip((parameters.PageNumber - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync();

            return new PagedResponse<Project>(projects, totalRecords, parameters.PageNumber, parameters.PageSize);
        }

        public async Task<IEnumerable<Project>> GetUserProjectsAsync(int userId)
        {
            return await _dbSet
                .Include(p => p.Owner)
                .Where(p => p.OwnerId == userId || p.Members.Any(m => m.Id == userId))
                .ToListAsync();
        }

        public async Task AddMemberAsync(int projectId, int userId)
        {
            var project = await _dbSet
                .Include(p => p.Members)
                .FirstOrDefaultAsync(p => p.Id == projectId);

            if (project != null)
            {
                var user = await _context.Users.FindAsync(userId);
                if (user != null && !project.Members.Any(m => m.Id == userId))
                {
                    project.Members.Add(user);
                }
            }
        }

        public async Task RemoveMemberAsync(int projectId, int userId)
        {
            var project = await _dbSet
                .Include(p => p.Members)
                .FirstOrDefaultAsync(p => p.Id == projectId);

            if (project != null)
            {
                var member = project.Members.FirstOrDefault(m => m.Id == userId);
                if (member != null)
                {
                    project.Members.Remove(member);
                }
            }
        }

        public async Task<bool> IsUserMemberAsync(int projectId, int userId)
        {
            return await _dbSet.AnyAsync(p => 
                p.Id == projectId && 
                (p.OwnerId == userId || p.Members.Any(m => m.Id == userId)));
        }
    }
}
