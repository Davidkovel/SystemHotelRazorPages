using SystemHotelRazorPages.Data;
using SystemHotelRazorPages.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SystemHotelRazorPages.Data;

namespace SystemHotelRazorPages.Pages.Rooms;

public class IndexModel : PageModel
{
    private readonly HotelDbContext _context;
    public IndexModel(HotelDbContext context) => _context = context;

    public List<Room> Rooms { get; set; } = new();
    public SelectList RoomTypeOptions { get; set; } = null!;
    public SelectList RoomStatusOptions { get; set; } = null!;

    public async Task OnGetAsync(string? type, string? status)
    {
        RoomTypeOptions = new SelectList(Enum.GetValues<RoomType>().Select(e => new { Value = e.ToString(), Text = e.ToString() }), "Value", "Text");
        RoomStatusOptions = new SelectList(Enum.GetValues<RoomStatus>().Select(e => new { Value = e.ToString(), Text = e.ToString() }), "Value", "Text");

        var query = _context.Rooms.AsQueryable();

        if (!string.IsNullOrEmpty(type) && Enum.TryParse<RoomType>(type, out var roomType))
            query = query.Where(r => r.Type == roomType);

        if (!string.IsNullOrEmpty(status) && Enum.TryParse<RoomStatus>(status, out var roomStatus))
            query = query.Where(r => r.Status == roomStatus);

        Rooms = await query.OrderBy(r => r.RoomNumber).ToListAsync();
    }
}