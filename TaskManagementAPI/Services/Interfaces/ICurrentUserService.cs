namespace TaskManagementAPI.Services.Interfaces
{
    public interface ICurrentUserService
    {
        int? UserId { get; }
        string? Email { get; }
        string? Role { get; }
        bool IsAdmin { get; }
        bool IsAuthenticated { get; }
    }
}
