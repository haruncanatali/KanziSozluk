using KanziSozluk.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KanziSozluk.Persistence.Configurations
{
    public class ComplaintConfiguration : IEntityTypeConfiguration<Complaint>
    {
        public void Configure(EntityTypeBuilder<Complaint> builder)
        {
            builder.Property(c => c.ComplaintType).IsRequired();
            builder.Property(c => c.ComplaintStatus).IsRequired();
            builder.Property(c => c.Content).HasMaxLength(500).IsRequired();
            builder.Property(c => c.Name).HasMaxLength(75).IsRequired();
            builder.Property(c => c.Surname).HasMaxLength(75).IsRequired();
            builder.Property(c => c.PhoneNumber).HasMaxLength(15);
            builder.Property(c => c.Email).HasMaxLength(100).IsRequired();
        }
    }
}
