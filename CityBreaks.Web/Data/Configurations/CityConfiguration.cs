using CityBreaks.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CityBreaks.Web.Data.Configurations;

public class CityConfiguration : IEntityTypeConfiguration<City>
{
    public void Configure(EntityTypeBuilder<City> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(100)
            .HasColumnName("name");

        builder.Property(c => c.CountryId)
            .HasColumnName("country_id");

        builder.HasMany(c => c.Properties)
            .WithOne(p => p.City)
            .HasForeignKey(p => p.CityId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasData(
            new City { Id = 1, Name = "London", CountryId = 1 },
            new City { Id = 2, Name = "Paris", CountryId = 2 },
            new City { Id = 3, Name = "Barcelona", CountryId = 3 },
            new City { Id = 4, Name = "Madrid", CountryId = 3 }
        );
    }
}
