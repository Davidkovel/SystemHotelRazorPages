using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SystemHotelRazorPages.Data;
using SystemHotelRazorPages.Models;

namespace SystemHotelRazorPages.Pages.Rooms;

public class CreateModel : PageModel
{
    private readonly HotelDbContext _context;
    public CreateModel(HotelDbContext context) => _context = context;

    [BindProperty]
    public Room Room { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        _context.Rooms.Add(Room);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Номер {Room.RoomNumber} успішно додано!";
        return RedirectToPage("Index");
    }
}
