using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagementAPI.DTOs;
using TaskManagementAPI.DTOs.User;
using TaskManagementAPI.Services.Interfaces;

namespace TaskManagementAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ICurrentUserService _currentUserService;

        public UsersController(
            IUserService userService,
            ICurrentUserService currentUserService)
        {
            _userService = userService;
            _currentUserService = currentUserService;
        }

        /// <summary>
        /// Get all users with pagination and filtering (Admin only)
        /// </summary>
        [Authorize(Roles = "Admin")]
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<UserDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetUsers([FromQuery] UserQueryParameters parameters)
        {
            var result = await _userService.GetUsersAsync(parameters);
            return Ok(ApiResponse<PagedResponse<UserDto>>.SuccessResponse(result));
        }

        /// <summary>
        /// Get current user's profile
        /// </summary>
        [HttpGet("me")]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCurrentUser()
        {
            if (!_currentUserService.UserId.HasValue)
            {
                return Unauthorized();
            }

            var result = await _userService.GetByIdAsync(_currentUserService.UserId.Value);
            
            if (result == null)
            {
                return NotFound(ApiResponse<object>.FailureResponse("User not found"));
            }

            return Ok(ApiResponse<UserDto>.SuccessResponse(result));
        }

        /// <summary>
        /// Get user by ID (Admin only)
        /// </summary>
        [Authorize(Roles = "Admin")]
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetUser(int id)
        {
            var result = await _userService.GetByIdAsync(id);
            
            if (result == null)
            {
                return NotFound(ApiResponse<object>.FailureResponse("User not found"));
            }

            return Ok(ApiResponse<UserDto>.SuccessResponse(result));
        }

        /// <summary>
        /// Update current user's profile
        /// </summary>
        [HttpPut("me")]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateCurrentUser([FromBody] UpdateUserDto dto)
        {
            if (!_currentUserService.UserId.HasValue)
            {
                return Unauthorized();
            }

            var result = await _userService.UpdateAsync(_currentUserService.UserId.Value, dto);
            
            if (result == null)
            {
                return BadRequest(ApiResponse<object>.FailureResponse("Update failed"));
            }

            return Ok(ApiResponse<UserDto>.SuccessResponse(result, "Profile updated successfully"));
        }

        /// <summary>
        /// Update user by ID (Admin only)
        /// </summary>
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserDto dto)
        {
            var result = await _userService.UpdateAsync(id, dto);
            
            if (result == null)
            {
                return NotFound(ApiResponse<object>.FailureResponse("User not found"));
            }

            return Ok(ApiResponse<UserDto>.SuccessResponse(result, "User updated successfully"));
        }

        /// <summary>
        /// Delete user (Admin only)
        /// </summary>
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var result = await _userService.DeleteAsync(id);
            
            if (!result)
            {
                return NotFound(ApiResponse<object>.FailureResponse("User not found"));
            }

            return Ok(ApiResponse<object>.SuccessResponse((object?)null, "User deleted successfully"));
        }

        /// <summary>
        /// Activate user (Admin only)
        /// </summary>
        [Authorize(Roles = "Admin")]
        [HttpPost("{id}/activate")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ActivateUser(int id)
        {
            var result = await _userService.ActivateAsync(id);
            
            if (!result)
            {
                return NotFound(ApiResponse<object>.FailureResponse("User not found"));
            }

            return Ok(ApiResponse<object>.SuccessResponse((object?)null, "User activated successfully"));
        }

        /// <summary>
        /// Deactivate user (Admin only)
        /// </summary>
        [Authorize(Roles = "Admin")]
        [HttpPost("{id}/deactivate")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeactivateUser(int id)
        {
            var result = await _userService.DeactivateAsync(id);
            
            if (!result)
            {
                return NotFound(ApiResponse<object>.FailureResponse("User not found"));
            }

            return Ok(ApiResponse<object>.SuccessResponse((object?)null, "User deactivated successfully"));
        }

        /// <summary>
        /// Change user role (Admin only)
        /// </summary>
        [Authorize(Roles = "Admin")]
        [HttpPost("{id}/change-role")]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ChangeRole(int id, [FromQuery] string role)
        {
            var result = await _userService.ChangeRoleAsync(id, role);
            
            if (result == null)
            {
                return NotFound(ApiResponse<object>.FailureResponse("User not found or invalid role"));
            }

            return Ok(ApiResponse<UserDto>.SuccessResponse(result, "Role changed successfully"));
        }
    }
}
