using Company.Auth.Application.Interface.Persistence.Repositories.Base;
using Company.Auth.Cross.Common;
using Company.Auth.Domain;

namespace Company.Auth.Application.Interface.Persistence.Repositories
{
    public interface IUserRepository : IEFCoreBaseRepository<User, PageQueryableFilter>
    {
        Task<User> ValidateUserByEmail(string email);   
        Task<User> GetUserWithRol(User user);
    }
}
