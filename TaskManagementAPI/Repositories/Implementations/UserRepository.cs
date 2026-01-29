using Microsoft.EntityFrameworkCore;
using TaskManagementAPI.Data;
using TaskManagementAPI.DTOs;
using TaskManagementAPI.DTOs.User;
using TaskManagementAPI.Entities;
using TaskManagementAPI.Enums;
using TaskManagementAPI.Repositories.Interfaces;

namespace TaskManagementAPI.Repositories.Implementations
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _dbSet
                .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
        }

        public async Task<PagedResponse<User>> GetUsersAsync(UserQueryParameters parameters)
        {
            var query = _dbSet.AsQueryable();

            // Search
            if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            {
                var searchTerm = parameters.SearchTerm.ToLower();
                query = query.Where(u => 
                    u.FirstName.ToLower().Contains(searchTerm) ||
                    u.LastName.ToLower().Contains(searchTerm) ||
                    u.Email.ToLower().Contains(searchTerm));
            }

            // Filter by role
            if (!string.IsNullOrWhiteSpace(parameters.Role) && 
                Enum.TryParse<UserRole>(parameters.Role, true, out var role))
            {
                query = query.Where(u => u.Role == role);
            }

            // Filter by active status
            if (parameters.IsActive.HasValue)
            {
                query = query.Where(u => u.IsActive == parameters.IsActive.Value);
            }

            // Sorting
            query = parameters.SortBy?.ToLower() switch
            {
                "email" => parameters.SortDescending 
                    ? query.OrderByDescending(u => u.Email) 
                    : query.OrderBy(u => u.Email),
                "firstname" => parameters.SortDescending 
                    ? query.OrderByDescending(u => u.FirstName) 
                    : query.OrderBy(u => u.FirstName),
                "createdat" => parameters.SortDescending 
                    ? query.OrderByDescending(u => u.CreatedAt) 
                    : query.OrderBy(u => u.CreatedAt),
                _ => query.OrderByDescending(u => u.CreatedAt)
            };

            var totalRecords = await query.CountAsync();
            var users = await query
                .Skip((parameters.PageNumber - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync();

            return new PagedResponse<User>(users, totalRecords, parameters.PageNumber, parameters.PageSize);
        }

        public async Task<bool> EmailExistsAsync(string email, int? excludeUserId = null)
        {
            return await _dbSet.AnyAsync(u => 
                u.Email.ToLower() == email.ToLower() && 
                (!excludeUserId.HasValue || u.Id != excludeUserId.Value));
        }
    }
}
