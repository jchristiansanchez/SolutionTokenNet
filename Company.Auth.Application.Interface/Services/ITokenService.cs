using Company.Auth.Application.Common;
using System.Security.Claims;

namespace Company.Auth.Application.Interface.Services
{
    public interface ITokenService
    {
        TokenDto GenerateToken(string email, string id, List<string> roles);
        ClaimsPrincipal ValidateToken(string token);
    }
}
 