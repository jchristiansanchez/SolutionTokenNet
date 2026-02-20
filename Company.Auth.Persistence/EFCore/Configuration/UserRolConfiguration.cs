using Company.Auth.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Company.Auth.Persistence.EFCore.Configuration
{
    internal class UserRolConfiguration : IEntityTypeConfiguration<UserRol>
    {
        public void Configure(EntityTypeBuilder<UserRol> builder)
        {
            builder.ToTable("ACCOUNT_USER_ROL");
            builder.HasKey(c => c.Id);
            builder.Property(m => m.Id).HasColumnName("ACCOUNT_USER_ROL_ID");
            builder.Property(m => m.UserId).HasColumnName("ACCOUNT_USER_ID");
            builder.Property(m => m.RolId).HasColumnName("ACCOUNT_ROL_ID");
            builder.Property(c => c.UserCreation).HasColumnName("USUARIO_CREACION");
            builder.Property(c => c.DateCreation).HasColumnName("FECHA_CREACION");
            builder.Property(c => c.UserModification).HasColumnName("USUARIO_ACTUALIZACION");
            builder.Property(c => c.DateModification).HasColumnName("FECHA_ACTUALIZACION");
            builder.Property(c => c.RowStatus).HasColumnName("ESTADO");
        }
    }
}
