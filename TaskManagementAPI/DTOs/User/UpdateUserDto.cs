using System.ComponentModel.DataAnnotations;

namespace TaskManagementAPI.DTOs.User
{
    public class UpdateUserDto
    {
        [Required]
        [StringLength(50, MinimumLength = 2)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(50, MinimumLength = 2)]
        public string LastName { get; set; } = string.Empty;
    }
}
