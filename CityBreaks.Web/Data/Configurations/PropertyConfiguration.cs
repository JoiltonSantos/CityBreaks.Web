using CityBreaks.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CityBreaks.Web.Data.Configurations;

public class PropertyConfiguration : IEntityTypeConfiguration<Property>
{
    public void Configure(EntityTypeBuilder<Property> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(200)
            .HasColumnName("name");

        builder.Property(p => p.PricePerNight)
            .HasColumnType("decimal(18,2)")
            .HasColumnName("price_per_night");

        builder.Property(p => p.CityId)
            .HasColumnName("city_id");

        builder.HasData(
            new Property { Id = 1, Name = "The Grand Hotel", PricePerNight = 150.00m, CityId = 1 },
            new Property { Id = 2, Name = "Riverside Inn", PricePerNight = 90.00m, CityId = 1 },
            new Property { Id = 3, Name = "Eiffel View Apartments", PricePerNight = 120.00m, CityId = 2 },
            new Property { Id = 4, Name = "Ramblas Hostel", PricePerNight = 45.00m, CityId = 3 },
            new Property { Id = 5, Name = "Madrid Centro Suites", PricePerNight = 80.00m, CityId = 4 }
        );

        builder.HasQueryFilter(p => p.DeletedAt == null);
    }
}
