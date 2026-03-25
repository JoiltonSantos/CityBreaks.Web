using CityBreaks.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CityBreaks.Web.Data.Configurations;

public class CountryConfiguration : IEntityTypeConfiguration<Country>
{
    public void Configure(EntityTypeBuilder<Country> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.CountryCode)
            .IsRequired()
            .HasMaxLength(2)
            .HasColumnName("country_code");

        builder.Property(c => c.CountryName)
            .IsRequired()
            .HasMaxLength(100)
            .HasColumnName("country_name");

        builder.HasMany(c => c.Cities)
            .WithOne(ci => ci.Country)
            .HasForeignKey(ci => ci.CountryId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasData(
            new Country { Id = 1, CountryCode = "GB", CountryName = "United Kingdom" },
            new Country { Id = 2, CountryCode = "FR", CountryName = "France" },
            new Country { Id = 3, CountryCode = "ES", CountryName = "Spain" }
        );
    }
}
