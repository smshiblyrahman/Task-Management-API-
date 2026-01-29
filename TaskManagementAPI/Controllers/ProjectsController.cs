using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagementAPI.DTOs;
using TaskManagementAPI.DTOs.Project;
using TaskManagementAPI.Services.Interfaces;

namespace TaskManagementAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectService _projectService;
        private readonly ICurrentUserService _currentUserService;

        public ProjectsController(
            IProjectService projectService,
            ICurrentUserService currentUserService)
        {
            _projectService = projectService;
            _currentUserService = currentUserService;
        }

        /// <summary>
        /// Get all projects with pagination and filtering
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<ProjectDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetProjects([FromQuery] ProjectQueryParameters parameters)
        {
            if (!_currentUserService.UserId.HasValue)
            {
                return Unauthorized();
            }

            var result = await _projectService.GetProjectsAsync(
                parameters, 
                _currentUserService.UserId.Value, 
                _currentUserService.IsAdmin);
            
            return Ok(ApiResponse<PagedResponse<ProjectDto>>.SuccessResponse(result));
        }

        /// <summary>
        /// Get project by ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<ProjectDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetProject(int id)
        {
            if (!_currentUserService.UserId.HasValue)
            {
                return Unauthorized();
            }

            var result = await _projectService.GetByIdAsync(
                id, 
                _currentUserService.UserId.Value, 
                _currentUserService.IsAdmin);
            
            if (result == null)
            {
                return NotFound(ApiResponse<object>.FailureResponse("Project not found or access denied"));
            }

            return Ok(ApiResponse<ProjectDto>.SuccessResponse(result));
        }

        /// <summary>
        /// Get project details including members and tasks
        /// </summary>
        [HttpGet("{id}/details")]
        [ProducesResponseType(typeof(ApiResponse<ProjectDetailDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetProjectDetails(int id)
        {
            if (!_currentUserService.UserId.HasValue)
            {
                return Unauthorized();
            }

            var result = await _projectService.GetDetailsByIdAsync(
                id, 
                _currentUserService.UserId.Value, 
                _currentUserService.IsAdmin);
            
            if (result == null)
            {
                return NotFound(ApiResponse<object>.FailureResponse("Project not found or access denied"));
            }

            return Ok(ApiResponse<ProjectDetailDto>.SuccessResponse(result));
        }

        /// <summary>
        /// Create a new project
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<ProjectDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateProject([FromBody] CreateProjectDto dto)
        {
            if (!_currentUserService.UserId.HasValue)
            {
                return Unauthorized();
            }

            var result = await _projectService.CreateAsync(dto, _currentUserService.UserId.Value);
            
            if (result == null)
            {
                return BadRequest(ApiResponse<object>.FailureResponse("Failed to create project"));
            }

            return CreatedAtAction(
                nameof(GetProject), 
                new { id = result.Id }, 
                ApiResponse<ProjectDto>.SuccessResponse(result, "Project created successfully"));
        }

        /// <summary>
        /// Update an existing project
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<ProjectDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateProject(int id, [FromBody] UpdateProjectDto dto)
        {
            if (!_currentUserService.UserId.HasValue)
            {
                return Unauthorized();
            }

            var result = await _projectService.UpdateAsync(
                id, 
                dto, 
                _currentUserService.UserId.Value, 
                _currentUserService.IsAdmin);
            
            if (result == null)
            {
                return NotFound(ApiResponse<object>.FailureResponse("Project not found or access denied"));
            }

            return Ok(ApiResponse<ProjectDto>.SuccessResponse(result, "Project updated successfully"));
        }

        /// <summary>
        /// Delete a project
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteProject(int id)
        {
            if (!_currentUserService.UserId.HasValue)
            {
                return Unauthorized();
            }

            var result = await _projectService.DeleteAsync(
                id, 
                _currentUserService.UserId.Value, 
                _currentUserService.IsAdmin);
            
            if (!result)
            {
                return NotFound(ApiResponse<object>.FailureResponse("Project not found or access denied"));
            }

            return Ok(ApiResponse<object>.SuccessResponse((object?)null, "Project deleted successfully"));
        }

        /// <summary>
        /// Add a member to the project
        /// </summary>
        [HttpPost("{id}/members/{memberId}")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> AddMember(int id, int memberId)
        {
            if (!_currentUserService.UserId.HasValue)
            {
                return Unauthorized();
            }

            var result = await _projectService.AddMemberAsync(
                id, 
                memberId, 
                _currentUserService.UserId.Value, 
                _currentUserService.IsAdmin);
            
            if (!result)
            {
                return NotFound(ApiResponse<object>.FailureResponse("Project not found or access denied"));
            }

            return Ok(ApiResponse<object>.SuccessResponse((object?)null, "Member added successfully"));
        }

        /// <summary>
        /// Remove a member from the project
        /// </summary>
        [HttpDelete("{id}/members/{memberId}")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> RemoveMember(int id, int memberId)
        {
            if (!_currentUserService.UserId.HasValue)
            {
                return Unauthorized();
            }

            var result = await _projectService.RemoveMemberAsync(
                id, 
                memberId, 
                _currentUserService.UserId.Value, 
                _currentUserService.IsAdmin);
            
            if (!result)
            {
                return NotFound(ApiResponse<object>.FailureResponse("Project not found or access denied"));
            }

            return Ok(ApiResponse<object>.SuccessResponse((object?)null, "Member removed successfully"));
        }
    }
}
