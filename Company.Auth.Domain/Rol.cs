using Company.Auth.Domain.Common;

namespace Company.Auth.Domain
{
    public class Rol : BaseAuditableEntity
    {
        public Rol()
        {
            UserRoles = new List<UserRol>();
        }
        public string Description { get; set; }

        List<UserRol> UserRoles { get; set; }
    }
}
