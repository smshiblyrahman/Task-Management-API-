using AutoMapper;
using TaskManagementAPI.DTOs;
using TaskManagementAPI.DTOs.User;
using TaskManagementAPI.Enums;
using TaskManagementAPI.Repositories.Interfaces;
using TaskManagementAPI.Services.Interfaces;

namespace TaskManagementAPI.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<UserService> _logger;

        public UserService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<UserService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<UserDto?> GetByIdAsync(int id)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id);
            return user != null ? _mapper.Map<UserDto>(user) : null;
        }

        public async Task<PagedResponse<UserDto>> GetUsersAsync(UserQueryParameters parameters)
        {
            var pagedUsers = await _unitOfWork.Users.GetUsersAsync(parameters);
            var userDtos = _mapper.Map<List<UserDto>>(pagedUsers.Data);
            
            return new PagedResponse<UserDto>(
                userDtos, 
                pagedUsers.TotalRecords, 
                pagedUsers.PageNumber, 
                pagedUsers.PageSize);
        }

        public async Task<UserDto?> UpdateAsync(int id, UpdateUserDto dto)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id);
            
            if (user == null)
            {
                return null;
            }

            user.FirstName = dto.FirstName;
            user.LastName = dto.LastName;

            await _unitOfWork.Users.UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("User updated: {UserId}", id);
            return _mapper.Map<UserDto>(user);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id);
            
            if (user == null)
            {
                return false;
            }

            // Soft delete
            user.IsDeleted = true;
            user.IsActive = false;

            await _unitOfWork.Users.UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("User deleted: {UserId}", id);
            return true;
        }

        public async Task<bool> ActivateAsync(int id)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id);
            
            if (user == null)
            {
                return false;
            }

            user.IsActive = true;
            await _unitOfWork.Users.UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("User activated: {UserId}", id);
            return true;
        }

        public async Task<bool> DeactivateAsync(int id)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id);
            
            if (user == null)
            {
                return false;
            }

            user.IsActive = false;
            await _unitOfWork.Users.UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("User deactivated: {UserId}", id);
            return true;
        }

        public async Task<UserDto?> ChangeRoleAsync(int id, string role)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id);
            
            if (user == null)
            {
                return null;
            }

            if (!Enum.TryParse<UserRole>(role, true, out var userRole))
            {
                return null;
            }

            user.Role = userRole;
            await _unitOfWork.Users.UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("User role changed: {UserId} to {Role}", id, role);
            return _mapper.Map<UserDto>(user);
        }
    }
}
