using CityBreaks.Web.Data;
using CityBreaks.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CityBreaks.Web.Pages;

public class EditPropertyModel : PageModel
{
    private readonly CityBreaksContext _context;

    public EditPropertyModel(CityBreaksContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Property Property { get; set; } = null!;

    public SelectList? CityList { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Property = await _context.Properties.FindAsync(id);
        
        if (Property == null)
        {
            return NotFound();
        }

        var cities = await _context.Cities.OrderBy(c => c.Name).ToListAsync();
        CityList = new SelectList(cities, nameof(City.Id), nameof(City.Name), Property.CityId);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var propertyToUpdate = await _context.Properties.FindAsync(id);
        
        if (propertyToUpdate == null)
        {
            return NotFound();
        }

        // Atualiza apenas os campos permitidos
        propertyToUpdate.Name = Property.Name;
        propertyToUpdate.PricePerNight = Property.PricePerNight;
        propertyToUpdate.CityId = Property.CityId;

        await _context.SaveChangesAsync();
        return RedirectToPage("/Index");
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var property = await _context.Properties
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.Id == id);
        
        if (property == null)
        {
            return NotFound();
        }

        property.DeletedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return RedirectToPage("/Index");
    }
}
