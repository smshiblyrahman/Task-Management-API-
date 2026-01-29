using TaskManagementAPI.DTOs;

namespace TaskManagementAPI.DTOs.Project
{
    public class ProjectQueryParameters : QueryParameters
    {
        public bool? IsCompleted { get; set; }
        public DateTime? StartDateFrom { get; set; }
        public DateTime? StartDateTo { get; set; }
        public int? OwnerId { get; set; }
    }
}
