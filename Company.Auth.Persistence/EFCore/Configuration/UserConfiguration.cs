using Company.Auth.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Company.Auth.Persistence.EFCore.Configuration
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("ACCOUNT_USER");
            builder.HasKey(c => c.Id);
            builder.Property(m => m.Id).HasColumnName("ACCOUNT_USER_ID");
            builder.Property(m => m.Email).HasColumnName("EMAIL");
            builder.Property(m => m.HashPassword).HasColumnName("PASSWORD");
            builder.Property(c => c.Salt).HasColumnName("SALT");
            builder.Property(c => c.UserCreation).HasColumnName("USUARIO_CREACION");
            builder.Property(c => c.DateCreation).HasColumnName("FECHA_CREACION");
            builder.Property(c => c.UserModification).HasColumnName("USUARIO_ACTUALIZACION");
            builder.Property(c => c.DateModification).HasColumnName("FECHA_ACTUALIZACION");
            builder.Property(c => c.RowStatus).HasColumnName("ESTADO");

        }
    }
}