using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SystemHotelRazorPages.Data;
using SystemHotelRazorPages.Models;

namespace SystemHotelRazorPages.Pages;

public class IndexModel : PageModel
{
    private readonly HotelDbContext _context;

    public IndexModel(HotelDbContext context) => _context = context;

    public int TotalRooms { get; set; }
    public int AvailableRooms { get; set; }
    public int ActiveBookings { get; set; }
    public int TotalClients { get; set; }
    public List<Booking> RecentBookings { get; set; } = new();

    public async Task OnGetAsync()
    {
        TotalRooms = await _context.Rooms.CountAsync();
        AvailableRooms = await _context.Rooms.CountAsync(r => r.Status == RoomStatus.Available);
        ActiveBookings = await _context.Bookings.CountAsync(b =>
            b.Status == BookingStatus.Confirmed || b.Status == BookingStatus.CheckedIn);
        TotalClients = await _context.Clients.CountAsync();

        RecentBookings = await _context.Bookings
            .Include(b => b.Client)
            .Include(b => b.Room)
            .Where(b => b.Status != BookingStatus.Cancelled && b.Status != BookingStatus.CheckedOut)
            .OrderByDescending(b => b.CreatedAt)
            .Take(5)
            .ToListAsync();
    }
}