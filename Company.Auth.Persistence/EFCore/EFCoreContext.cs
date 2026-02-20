using Company.Auth.Application.Interface.Services;
using Company.Auth.Domain;
using Company.Auth.Domain.Common;
using Company.Auth.Persistence.EFCore.Configuration;
using Microsoft.EntityFrameworkCore;

namespace Company.Auth.Persistence.EFCore
{
    public class EFCoreContext : DbContext
    {
        private readonly IUserContextService _userContextService;
        public EFCoreContext(IUserContextService userContextService, DbContextOptions<EFCoreContext> options)
          : base(options)
        {
            _userContextService = userContextService;
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.ApplyConfiguration(new UserConfiguration());
            builder.ApplyConfiguration(new UserRolConfiguration());
            builder.ApplyConfiguration(new RolConfiguration());

        }
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SaveAuditableEntity();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void SaveAuditableEntity()
        {
            var userName = _userContextService.GetUserName();

            foreach (var entry in ChangeTracker.Entries<BaseAuditableEntity>().Where(e => e.State == EntityState.Added))
            {
                entry.Entity.UserCreation = userName;
                entry.Entity.DateCreation = DateTime.UtcNow;
            }

            foreach (var entry in ChangeTracker.Entries<BaseAuditableEntity>().Where(e => e.State == EntityState.Modified))
            {
                entry.Entity.UserModification = userName;
                entry.Entity.DateModification = DateTime.UtcNow;
            }
        }

        public DbSet<User> Users { get; set; }
        public DbSet<UserRol> UserRoles { get; set; }
        public DbSet<Rol> Roles { get; set; }
    }
}
