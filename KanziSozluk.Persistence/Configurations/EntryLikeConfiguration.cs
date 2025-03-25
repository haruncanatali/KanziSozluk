using KanziSozluk.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KanziSozluk.Persistence.Configurations
{
    public class EntryLikeConfiguration : IEntityTypeConfiguration<EntryLike>
    {
        public void Configure(EntityTypeBuilder<EntryLike> builder)
        {
            builder.Property(c => c.EntryId).IsRequired();
        }
    }
}
