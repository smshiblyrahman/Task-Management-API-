using System.ComponentModel.DataAnnotations;

namespace TaskManagementAPI.DTOs.Auth
{
    public class RefreshTokenDto
    {
        [Required]
        public string RefreshToken { get; set; } = string.Empty;
    }
}
