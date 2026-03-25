using CityBreaks.Web.Data;
using CityBreaks.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace CityBreaks.Web.Services;

public class PropertyService : IPropertyService
{
    private readonly CityBreaksContext _context;

    public PropertyService(CityBreaksContext context)
    {
        _context = context;
    }

    public async Task DeleteAsync(int id)
    {
        var property = await _context.Properties
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.Id == id);
        
        if (property != null)
        {
            property.DeletedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<Property>> GetFilteredAsync(
        decimal? minPrice,
        decimal? maxPrice,
        string? cityName,
        string? propertyName)
    {
        var query = _context.Properties
            .Include(p => p.City)
                .ThenInclude(c => c.Country)
            .AsQueryable();

        if (minPrice.HasValue)
        {
            query = query.Where(p => p.PricePerNight >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            query = query.Where(p => p.PricePerNight <= maxPrice.Value);
        }

        if (!string.IsNullOrWhiteSpace(cityName))
        {
            query = query.Where(p => EF.Functions.Collate(p.City.Name, "NOCASE").Contains(cityName));
        }

        if (!string.IsNullOrWhiteSpace(propertyName))
        {
            query = query.Where(p => EF.Functions.Collate(p.Name, "NOCASE").Contains(propertyName));
        }

        return await query.ToListAsync();
    }
}
