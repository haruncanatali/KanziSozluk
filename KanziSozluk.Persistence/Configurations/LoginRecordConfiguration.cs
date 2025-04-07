using KanziSozluk.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KanziSozluk.Persistence.Configurations
{
    public class LoginRecordConfiguration : IEntityTypeConfiguration<LoginRecord>
    {
        public void Configure(EntityTypeBuilder<LoginRecord> builder)
        {
            builder.Property(lr => lr.IpAddress).HasMaxLength(45).IsRequired();
            builder.Property(lr => lr.Country).HasMaxLength(500);
            builder.Property(lr => lr.CountryCode).HasMaxLength(50);
            builder.Property(lr => lr.Region).HasMaxLength(500);
            builder.Property(lr => lr.RegionName).HasMaxLength(500);
            builder.Property(lr => lr.City).HasMaxLength(500);
            builder.Property(lr => lr.Zip).HasMaxLength(70);
            builder.Property(lr => lr.Lat).HasPrecision(10,6);
            builder.Property(lr => lr.Lon).HasPrecision(10,6);
            builder.Property(lr => lr.Timezone).HasMaxLength(500);
            builder.Property(lr => lr.Isp).HasMaxLength(500);
            builder.Property(lr => lr.Org).HasMaxLength(500);
            builder.Property(lr => lr.As).HasMaxLength(500);
            builder.Property(lr => lr.OperatingSystem).HasMaxLength(500);
            builder.Property(lr => lr.IsSuccessfull).HasDefaultValue(false).IsRequired();
            builder.Property(lr => lr.Message).HasMaxLength(500);
        }
    }
}
