using KanziSozluk.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KanziSozluk.Persistence.Configurations
{
    public class TopicCategoryConfiguration : IEntityTypeConfiguration<TopicCategory>
    {
        public void Configure(EntityTypeBuilder<TopicCategory> builder)
        {
            builder.Property(c => c.Name).HasMaxLength(25).IsRequired();
            builder.Property(c => c.Description).HasMaxLength(2500);
            builder.Property(c => c.Status).IsRequired();
        }
    }
}
