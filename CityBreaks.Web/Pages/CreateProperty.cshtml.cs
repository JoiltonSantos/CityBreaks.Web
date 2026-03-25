using CityBreaks.Web.Data;
using CityBreaks.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CityBreaks.Web.Pages;

public class CreatePropertyModel : PageModel
{
    private readonly CityBreaksContext _context;

    public CreatePropertyModel(CityBreaksContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Property Property { get; set; } = new();

    public SelectList? CityList { get; set; }

    public async Task OnGetAsync()
    {
        var cities = await _context.Cities.OrderBy(c => c.Name).ToListAsync();
        CityList = new SelectList(cities, nameof(City.Id), nameof(City.Name));
    }

    public async Task<IActionResult> OnPostAsync()
    {
        // Remove validação da propriedade de navegação City
        ModelState.Remove("Property.City");
        
        if (!ModelState.IsValid)
        {
            var cities = await _context.Cities.OrderBy(c => c.Name).ToListAsync();
            CityList = new SelectList(cities, nameof(City.Id), nameof(City.Name));
            return Page();
        }

        await _context.Properties.AddAsync(Property);
        await _context.SaveChangesAsync();
        return RedirectToPage("/Index");
    }
}
