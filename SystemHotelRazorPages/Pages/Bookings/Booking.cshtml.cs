using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SystemHotelRazorPages.Data;
using SystemHotelRazorPages.Models;

namespace SystemHotelRazorPages.Pages.Bookings;

public class CreateModel : PageModel
{
    private readonly HotelDbContext _context;
    public CreateModel(HotelDbContext context) => _context = context;

    [BindProperty]
    public Booking Booking { get; set; } = new()
    {
        CheckInDate    = DateTime.UtcNow.Date,
        CheckOutDate   = DateTime.UtcNow.Date.AddDays(1),
        NumberOfGuests = 1
    };

    public SelectList ClientOptions { get; set; } = null!;
    public SelectList RoomOptions   { get; set; } = null!;

    public async Task OnGetAsync()
    {
        await PopulateSelectListsAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        ModelState.Remove("Booking.Client");
        ModelState.Remove("Booking.Room");
        ModelState.Remove("Booking.BookingServices");

        if (!ModelState.IsValid)
        {
            await PopulateSelectListsAsync();
            return Page();
        }

        Booking.CheckInDate  = DateTime.SpecifyKind(Booking.CheckInDate,  DateTimeKind.Utc);
        Booking.CheckOutDate = DateTime.SpecifyKind(Booking.CheckOutDate, DateTimeKind.Utc);
        Booking.CreatedAt    = DateTime.UtcNow;

        if (Booking.TotalAmount == 0)
        {
            var room = await _context.Rooms.FindAsync(Booking.RoomId);
            if (room != null)
            {
                var nights = (Booking.CheckOutDate - Booking.CheckInDate).Days;
                Booking.TotalAmount = room.PricePerNight * (nights > 0 ? nights : 1);
            }
        }

        _context.Bookings.Add(Booking);
        await _context.SaveChangesAsync();

        TempData["Success"] = $"Бронювання #{Booking.Id} успішно створено!";
        return RedirectToPage("Index");
    }

    private async Task PopulateSelectListsAsync()
    {
        var clients = await _context.Clients
            .OrderBy(c => c.LastName)
            .ToListAsync();

        ClientOptions = new SelectList(
            clients.Select(c => new { c.Id, Name = $"{c.FirstName} {c.LastName}" }),
            "Id", "Name");

        var rooms = await _context.Rooms
            .Where(r => r.Status == RoomStatus.Available)
            .OrderBy(r => r.RoomNumber)
            .ToListAsync();

        RoomOptions = new SelectList(
            rooms.Select(r => new { r.Id, Name = $"{r.RoomNumber} – {r.Type} – {r.PricePerNight:C}/ніч" }),
            "Id", "Name");
    }
}

public class EditModel : PageModel
{
    private readonly HotelDbContext _context;
    public EditModel(HotelDbContext context) => _context = context;

    [BindProperty]
    public Booking Booking { get; set; } = null!;
    public SelectList ClientOptions { get; set; } = null!;
    public SelectList RoomOptions { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking == null) return NotFound();
        Booking = booking;
        await PopulateSelectListsAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await PopulateSelectListsAsync();
            return Page();
        }
        _context.Bookings.Update(Booking);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Бронювання оновлено!";
        return RedirectToPage("Index");
    }

    private async Task PopulateSelectListsAsync()
    {
        var clients = await _context.Clients.OrderBy(c => c.LastName).ToListAsync();
        ClientOptions = new SelectList(clients.Select(c => new { c.Id, Name = $"{c.FirstName} {c.LastName}" }), "Id", "Name");
        var rooms = await _context.Rooms.OrderBy(r => r.RoomNumber).ToListAsync();
        RoomOptions = new SelectList(rooms.Select(r => new { r.Id, Name = $"{r.RoomNumber} – {r.Type}" }), "Id", "Name");
    }
}

public class DeleteModel : PageModel
{
    private readonly HotelDbContext _context;
    public DeleteModel(HotelDbContext context) => _context = context;

    [BindProperty]
    public Booking Booking { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var b = await _context.Bookings.Include(x => x.Client).Include(x => x.Room).FirstOrDefaultAsync(x => x.Id == id);
        if (b == null) return NotFound();
        Booking = b;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var b = await _context.Bookings.FindAsync(Booking.Id);
        if (b != null) { _context.Bookings.Remove(b); await _context.SaveChangesAsync(); }
        TempData["Success"] = "Бронювання видалено!";
        return RedirectToPage("Index");
    }
}