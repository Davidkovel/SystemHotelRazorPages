using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SystemHotelRazorPages.Data;
using SystemHotelRazorPages.Models;

namespace SystemHotelRazorPages.Pages.Rooms;

public class EditModel : PageModel
{
    private readonly HotelDbContext _context;
    public EditModel(HotelDbContext context) => _context = context;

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
        if (!ModelState.IsValid) return Page();

        _context.Rooms.Update(Room);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Номер {Room.RoomNumber} оновлено!";
        return RedirectToPage("Index");
    }
}