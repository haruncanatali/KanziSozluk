using KanziSozluk.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KanziSozluk.Persistence.Configurations
{
    public class UsersPermissionConfiguration : IEntityTypeConfiguration<UsersPermission>
    {
        public void Configure(EntityTypeBuilder<UsersPermission> builder)
        {
            builder.Property(c => c.UserId).IsRequired();
            builder.Property(c => c.Permission).IsRequired();
        }
    }
}
