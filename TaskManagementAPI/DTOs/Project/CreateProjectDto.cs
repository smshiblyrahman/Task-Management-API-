using System.ComponentModel.DataAnnotations;

namespace TaskManagementAPI.DTOs.Project
{
    public class CreateProjectDto
    {
        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }
        
        public List<int> MemberIds { get; set; } = new();
    }
}
