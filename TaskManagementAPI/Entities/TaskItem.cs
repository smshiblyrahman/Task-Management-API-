using TaskManagementAPI.Enums;

namespace TaskManagementAPI.Entities
{
    public class TaskItem : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public TaskItemStatus Status { get; set; } = TaskItemStatus.Todo;
        public TaskPriority Priority { get; set; } = TaskPriority.Medium;
        public DateTime? DueDate { get; set; }
        public DateTime? CompletedAt { get; set; }
        public int? EstimatedHours { get; set; }
        public int? ActualHours { get; set; }
        
        // Foreign keys
        public int ProjectId { get; set; }
        public int? AssigneeId { get; set; }
        public int CreatedById { get; set; }
        
        // Navigation properties
        public virtual Project Project { get; set; } = null!;
        public virtual User? Assignee { get; set; }
        public virtual User CreatedBy { get; set; } = null!;
    }
}
