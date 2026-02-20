using Company.Auth.Domain.Common;

namespace Company.Auth.Domain
{
    public class UserRol : BaseAuditableEntity
    {
        public int RolId { get; set; }
        public Rol Rol { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
    }
}
