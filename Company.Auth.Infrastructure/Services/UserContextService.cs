using Company.Auth.Application.Interface.Services;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Company.Auth.Infrastructure.Services
{
    public class UserContextService : IUserContextService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserContextService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string GetUserName()
        {
            var claim = _httpContextAccessor.HttpContext?.User?.Claims
                .FirstOrDefault(x => x.Type == ClaimTypes.Name);
            return claim?.Value ?? "System";
        }

        public string GetUserId()
        {
            var claim = _httpContextAccessor.HttpContext?.User?.Claims
                .FirstOrDefault(x => x.Type == "id");
            return claim?.Value ?? string.Empty;
        }

        public List<string> GetUserRoles()
        {
            return _httpContextAccessor.HttpContext?.User?.Claims
                .Where(x => x.Type == ClaimTypes.Role)
                .Select(x => x.Value)
                .ToList() ?? new List<string>();
        }
    }
}