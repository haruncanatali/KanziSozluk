using KanziSozluk.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KanziSozluk.Persistence.Configurations
{
    public class TopicConfiguration : IEntityTypeConfiguration<Topic>
    {
        public void Configure(EntityTypeBuilder<Topic> builder)
        {
            builder.Property(c => c.Title).HasMaxLength(150).IsRequired();
            builder.Property(c => c.TopicCategoryId).IsRequired();
            builder.Property(c => c.Status).IsRequired();
        }
    }
}
