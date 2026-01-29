using TaskManagementAPI.DTOs;
using TaskManagementAPI.DTOs.User;
using TaskManagementAPI.Entities;

namespace TaskManagementAPI.Repositories.Interfaces
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User?> GetByEmailAsync(string email);
        Task<PagedResponse<User>> GetUsersAsync(UserQueryParameters parameters);
        Task<bool> EmailExistsAsync(string email, int? excludeUserId = null);
    }
}
