using TaskManagementAPI.DTOs.Task;
using TaskManagementAPI.DTOs.User;

namespace TaskManagementAPI.DTOs.Project
{
    public class ProjectDetailDto : ProjectDto
    {
        public List<UserDto> Members { get; set; } = new();
        public List<TaskDto> Tasks { get; set; } = new();
    }
}
