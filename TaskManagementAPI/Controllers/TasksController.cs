using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagementAPI.DTOs;
using TaskManagementAPI.DTOs.Task;
using TaskManagementAPI.Services.Interfaces;

namespace TaskManagementAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;
        private readonly ICurrentUserService _currentUserService;

        public TasksController(
            ITaskService taskService,
            ICurrentUserService currentUserService)
        {
            _taskService = taskService;
            _currentUserService = currentUserService;
        }

        /// <summary>
        /// Get all tasks with pagination and filtering
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<TaskDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTasks([FromQuery] TaskQueryParameters parameters)
        {
            if (!_currentUserService.UserId.HasValue)
            {
                return Unauthorized();
            }

            var result = await _taskService.GetTasksAsync(
                parameters, 
                _currentUserService.UserId.Value, 
                _currentUserService.IsAdmin);
            
            return Ok(ApiResponse<PagedResponse<TaskDto>>.SuccessResponse(result));
        }

        /// <summary>
        /// Get task by ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<TaskDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetTask(int id)
        {
            if (!_currentUserService.UserId.HasValue)
            {
                return Unauthorized();
            }

            var result = await _taskService.GetByIdAsync(
                id, 
                _currentUserService.UserId.Value, 
                _currentUserService.IsAdmin);
            
            if (result == null)
            {
                return NotFound(ApiResponse<object>.FailureResponse("Task not found or access denied"));
            }

            return Ok(ApiResponse<TaskDto>.SuccessResponse(result));
        }

        /// <summary>
        /// Get my assigned tasks
        /// </summary>
        [HttpGet("my-tasks")]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<TaskDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMyTasks([FromQuery] TaskQueryParameters parameters)
        {
            if (!_currentUserService.UserId.HasValue)
            {
                return Unauthorized();
            }

            parameters.AssigneeId = _currentUserService.UserId.Value;
            
            var result = await _taskService.GetTasksAsync(
                parameters, 
                _currentUserService.UserId.Value, 
                _currentUserService.IsAdmin);
            
            return Ok(ApiResponse<PagedResponse<TaskDto>>.SuccessResponse(result));
        }

        /// <summary>
        /// Get task statistics
        /// </summary>
        [HttpGet("statistics")]
        [ProducesResponseType(typeof(ApiResponse<Dictionary<string, int>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetStatistics(
            [FromQuery] int? projectId, 
            [FromQuery] int? userId)
        {
            var result = await _taskService.GetStatisticsAsync(projectId, userId);
            return Ok(ApiResponse<Dictionary<string, int>>.SuccessResponse(result));
        }

        /// <summary>
        /// Create a new task
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<TaskDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateTask([FromBody] CreateTaskDto dto)
        {
            if (!_currentUserService.UserId.HasValue)
            {
                return Unauthorized();
            }

            var result = await _taskService.CreateAsync(dto, _currentUserService.UserId.Value);
            
            if (result == null)
            {
                return BadRequest(ApiResponse<object>.FailureResponse("Failed to create task. Project may not exist."));
            }

            return CreatedAtAction(
                nameof(GetTask), 
                new { id = result.Id }, 
                ApiResponse<TaskDto>.SuccessResponse(result, "Task created successfully"));
        }

        /// <summary>
        /// Update an existing task
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<TaskDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateTask(int id, [FromBody] UpdateTaskDto dto)
        {
            if (!_currentUserService.UserId.HasValue)
            {
                return Unauthorized();
            }

            var result = await _taskService.UpdateAsync(
                id, 
                dto, 
                _currentUserService.UserId.Value, 
                _currentUserService.IsAdmin);
            
            if (result == null)
            {
                return NotFound(ApiResponse<object>.FailureResponse("Task not found or access denied"));
            }

            return Ok(ApiResponse<TaskDto>.SuccessResponse(result, "Task updated successfully"));
        }

        /// <summary>
        /// Update task status only
        /// </summary>
        [HttpPatch("{id}/status")]
        [ProducesResponseType(typeof(ApiResponse<TaskDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateStatus(int id, [FromQuery] string status)
        {
            if (!_currentUserService.UserId.HasValue)
            {
                return Unauthorized();
            }

            var result = await _taskService.UpdateStatusAsync(
                id, 
                status, 
                _currentUserService.UserId.Value, 
                _currentUserService.IsAdmin);
            
            if (result == null)
            {
                return NotFound(ApiResponse<object>.FailureResponse("Task not found, access denied, or invalid status"));
            }

            return Ok(ApiResponse<TaskDto>.SuccessResponse(result, "Task status updated successfully"));
        }

        /// <summary>
        /// Delete a task
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteTask(int id)
        {
            if (!_currentUserService.UserId.HasValue)
            {
                return Unauthorized();
            }

            var result = await _taskService.DeleteAsync(
                id, 
                _currentUserService.UserId.Value, 
                _currentUserService.IsAdmin);
            
            if (!result)
            {
                return NotFound(ApiResponse<object>.FailureResponse("Task not found or access denied"));
            }

            return Ok(ApiResponse<object>.SuccessResponse((object?)null, "Task deleted successfully"));
        }
    }
}
