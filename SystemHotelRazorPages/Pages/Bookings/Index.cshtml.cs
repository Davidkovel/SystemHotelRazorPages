using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SystemHotelRazorPages.Data;
using SystemHotelRazorPages.Models;

namespace SystemHotelRazorPages.Pages.Bookings;

public class IndexModel : PageModel
{
    private readonly HotelDbContext _context;
    public IndexModel(HotelDbContext context) => _context = context;

    public List<Booking> Bookings { get; set; } = new();
    public SelectList StatusOptions { get; set; } = null!;
    public string? Search { get; set; }

    public async Task OnGetAsync(string? status, string? search)
    {
        Search = search;
        StatusOptions = new SelectList(Enum.GetValues<BookingStatus>().Select(e => new { Value = e.ToString(), Text = e.ToString() }), "Value", "Text");

        var query = _context.Bookings.Include(b => b.Client).Include(b => b.Room).AsQueryable();

        if (!string.IsNullOrEmpty(status) && Enum.TryParse<BookingStatus>(status, out var s))
            query = query.Where(b => b.Status == s);

        if (!string.IsNullOrEmpty(search))
        {
            var lower = search.ToLower();
            query = query.Where(b => b.Client.FirstName.ToLower().Contains(lower) || b.Client.LastName.ToLower().Contains(lower));
        }

        Bookings = await query.OrderByDescending(b => b.CreatedAt).ToListAsync();
    }
}