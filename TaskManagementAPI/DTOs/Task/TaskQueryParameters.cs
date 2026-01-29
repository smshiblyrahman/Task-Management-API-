using TaskManagementAPI.DTOs;
using TaskManagementAPI.Enums;

namespace TaskManagementAPI.DTOs.Task
{
    public class TaskQueryParameters : QueryParameters
    {
        public TaskItemStatus? Status { get; set; }
        public TaskPriority? Priority { get; set; }
        public int? ProjectId { get; set; }
        public int? AssigneeId { get; set; }
        public DateTime? DueDateFrom { get; set; }
        public DateTime? DueDateTo { get; set; }
        public bool? IsOverdue { get; set; }
    }
}
