using Company.Auth.Application.Interface.Persistence.Repositories;
using Company.Auth.Cross.Common;
using Company.Auth.Domain;
using Company.Auth.Persistence.EFCore;
using Company.Auth.Persistence.Repositories.Base;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Company.Auth.Persistence.Repositories
{
    public class UserRepository : EFCoreBaseRepository<User, PageQueryableFilter>, IUserRepository
    {
        private readonly EFCoreContext _applicationDbContext;

        public UserRepository(EFCoreContext applicationDbContext) : base(applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
        }

        public async Task<User> GetUserWithRol(User user)
        {
            var userRol = await _applicationDbContext.Users
                            .Include(x => x.UsersRoles)
                            .ThenInclude(x => x.Rol)
                            .FirstOrDefaultAsync(x => x.Id == user.Id);
            return userRol;
        }

        public async Task<User> ValidateUserByEmail(string email)
        {
            var emailParam = new SqlParameter("@pEmail", email);

            var validatedUser = await _applicationDbContext.Users
                .Include(u => u.UsersRoles)
                .ThenInclude(ur => ur.Rol)
                .FirstOrDefaultAsync(u => u.Email == email);
            return validatedUser;
        }
    }
}
