using TaskManagementAPI.DTOs;

namespace TaskManagementAPI.DTOs.User
{
    public class UserQueryParameters : QueryParameters
    {
        public string? Role { get; set; }
        public bool? IsActive { get; set; }
    }
}
