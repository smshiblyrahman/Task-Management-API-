using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagementAPI.DTOs;
using TaskManagementAPI.DTOs.Auth;
using TaskManagementAPI.Services.Interfaces;

namespace TaskManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ICurrentUserService _currentUserService;

        public AuthController(
            IAuthService authService,
            ICurrentUserService currentUserService)
        {
            _authService = authService;
            _currentUserService = currentUserService;
        }

        /// <summary>
        /// Register a new user
        /// </summary>
        [HttpPost("register")]
        [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            var result = await _authService.RegisterAsync(dto);
            
            if (result == null)
            {
                return BadRequest(ApiResponse<object>.FailureResponse(
                    "Registration failed. Email may already be in use."));
            }

            return Ok(ApiResponse<AuthResponseDto>.SuccessResponse(
                result, "Registration successful"));
        }

        /// <summary>
        /// Login with email and password
        /// </summary>
        [HttpPost("login")]
        [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var result = await _authService.LoginAsync(dto);
            
            if (result == null)
            {
                return Unauthorized(ApiResponse<object>.FailureResponse(
                    "Invalid credentials or account is deactivated."));
            }

            return Ok(ApiResponse<AuthResponseDto>.SuccessResponse(
                result, "Login successful"));
        }

        /// <summary>
        /// Refresh access token using refresh token
        /// </summary>
        [HttpPost("refresh-token")]
        [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenDto dto)
        {
            var result = await _authService.RefreshTokenAsync(dto.RefreshToken);
            
            if (result == null)
            {
                return Unauthorized(ApiResponse<object>.FailureResponse(
                    "Invalid or expired refresh token."));
            }

            return Ok(ApiResponse<AuthResponseDto>.SuccessResponse(
                result, "Token refreshed successfully"));
        }

        /// <summary>
        /// Revoke refresh token (logout)
        /// </summary>
        [Authorize]
        [HttpPost("revoke-token")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RevokeToken([FromBody] RefreshTokenDto dto)
        {
            var result = await _authService.RevokeTokenAsync(dto.RefreshToken);
            
            if (!result)
            {
                return BadRequest(ApiResponse<object>.FailureResponse(
                    "Invalid or already revoked token."));
            }

            return Ok(ApiResponse<object>.SuccessResponse(
                (object?)null, "Token revoked successfully"));
        }

        /// <summary>
        /// Change current user's password
        /// </summary>
        [Authorize]
        [HttpPost("change-password")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {
            if (!_currentUserService.UserId.HasValue)
            {
                return Unauthorized();
            }

            var result = await _authService.ChangePasswordAsync(
                _currentUserService.UserId.Value, dto);
            
            if (!result)
            {
                return BadRequest(ApiResponse<object>.FailureResponse(
                    "Invalid current password."));
            }

            return Ok(ApiResponse<object>.SuccessResponse(
                (object?)null, "Password changed successfully"));
        }
    }
}
