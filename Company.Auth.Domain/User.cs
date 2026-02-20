using Company.Auth.Domain.Common;

namespace Company.Auth.Domain
{
    public class User : BaseAuditableEntity
    {
        public User()
        {
            UsersRoles = new List<UserRol>();
        }
        public string Email { get; set; }
        public byte[] HashPassword { get; set; }
        public byte[] Salt { get; set; } = new byte[32];

        public List<UserRol> UsersRoles { get; set; }
    }
}
