using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SystemHotelRazorPages.Data;
using SystemHotelRazorPages.Models;

namespace SystemHotelRazorPages.Pages.Clients;

public class IndexModel : PageModel
{
    private readonly HotelDbContext _context;
    public IndexModel(HotelDbContext context) => _context = context;

    public List<Client> Clients { get; set; } = new();
    public string? Search { get; set; }

    public async Task OnGetAsync(string? search)
    {
        Search = search;
        var query = _context.Clients.Include(c => c.Bookings).AsQueryable();

        if (!string.IsNullOrEmpty(search))
        {
            var lower = search.ToLower();
            query = query.Where(c =>
                c.FirstName.ToLower().Contains(lower) ||
                c.LastName.ToLower().Contains(lower) ||
                c.Email.ToLower().Contains(lower) ||
                c.Phone.Contains(lower));
        }

        Clients = await query.OrderBy(c => c.LastName).ToListAsync();
    }
}