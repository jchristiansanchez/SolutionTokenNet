namespace Company.Auth.Application.Interface.Services
{
    public interface IUserContextService
    {
        string GetUserName();
        string GetUserId();
        List<string> GetUserRoles();
    }
}
