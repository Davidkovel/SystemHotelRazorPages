using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SystemHotelRazorPages.Data;
using SystemHotelRazorPages.Models;

namespace SystemHotelRazorPages.Pages.Rooms;

public class DeleteModel : PageModel
{
    private readonly HotelDbContext _context;
    public DeleteModel(HotelDbContext context) => _context = context;

    [BindProperty]
    public Room Room { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var room = await _context.Rooms.FindAsync(id);
        if (room == null) return NotFound();
        Room = room;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var room = await _context.Rooms.FindAsync(Room.Id);
        if (room != null)
        {
            _context.Rooms.Remove(room);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Номер {room.RoomNumber} видалено!";
        }
        return RedirectToPage("Index");
    }
}