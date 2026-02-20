using Company.Auth.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Company.Auth.Persistence.EFCore.Configuration
{
    public class RolConfiguration : IEntityTypeConfiguration<Rol>
    {
        public void Configure(EntityTypeBuilder<Rol> builder)
        {
            builder.ToTable("ACCOUNT_ROL");
            builder.HasKey(c => c.Id);
            builder.Property(m => m.Id).HasColumnName("ACCOUNT_ROL_ID");
            builder.Property(m => m.Description).HasColumnName("DESCRIPTION");
            builder.Property(c => c.UserCreation).HasColumnName("USUARIO_CREACION");
            builder.Property(c => c.DateCreation).HasColumnName("FECHA_CREACION");
            builder.Property(c => c.UserModification).HasColumnName("USUARIO_ACTUALIZACION");
            builder.Property(c => c.DateModification).HasColumnName("FECHA_ACTUALIZACION");
            builder.Property(c => c.RowStatus).HasColumnName("ESTADO");

        }
    }
}
