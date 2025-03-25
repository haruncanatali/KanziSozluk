using KanziSozluk.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KanziSozluk.Persistence.Configurations
{
    public class EntryConfiguration : IEntityTypeConfiguration<Entry>
    {
        public void Configure(EntityTypeBuilder<Entry> builder)
        {
            builder.Property(c => c.Content).HasMaxLength(5000);
            builder.Property(c => c.Status).IsRequired();
            builder.Property(c => c.UserId).IsRequired();
            builder.Property(c => c.TopicId).IsRequired();
        }
    }
}
