using KanziSozluk.Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KanziSozluk.Persistence.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.Property(c => c.FirstName).HasMaxLength(75).IsRequired();
            builder.Property(c => c.Surname).HasMaxLength(75).IsRequired();
            builder.Property(c=>c.ProfilePhoto).HasMaxLength(255);
            builder.Property(c => c.VerificationCode).HasMaxLength(25);
            builder.Property(c => c.Birthdate).IsRequired();
            builder.Property(c => c.Gender).IsRequired();
            builder.Property(c => c.Status).IsRequired();
        }
    }
}
