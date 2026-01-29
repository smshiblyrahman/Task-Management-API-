using TaskManagementAPI.DTOs;
using TaskManagementAPI.DTOs.User;

namespace TaskManagementAPI.Services.Interfaces
{
    public interface IUserService
    {
        Task<UserDto?> GetByIdAsync(int id);
        Task<PagedResponse<UserDto>> GetUsersAsync(UserQueryParameters parameters);
        Task<UserDto?> UpdateAsync(int id, UpdateUserDto dto);
        Task<bool> DeleteAsync(int id);
        Task<bool> ActivateAsync(int id);
        Task<bool> DeactivateAsync(int id);
        Task<UserDto?> ChangeRoleAsync(int id, string role);
    }
}
