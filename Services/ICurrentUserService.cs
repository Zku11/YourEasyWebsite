namespace YourEasyWebsite.Services
{
    public interface ICurrentUserService
    {
        string? GetUserId();
        bool IsAuthenticated();
    }
}
