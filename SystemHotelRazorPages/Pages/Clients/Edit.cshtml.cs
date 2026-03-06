using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SystemHotelRazorPages.Data;
using SystemHotelRazorPages.Models;

namespace SystemHotelRazorPages.Pages.Clients;

public class EditModel : PageModel
{
    private readonly HotelDbContext _context;
    public EditModel(HotelDbContext context) => _context = context;

    [BindProperty]
    public Client Client { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var client = await _context.Clients.FindAsync(id);
        if (client == null) return NotFound();
        Client = client;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        _context.Clients.Update(Client);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Дані клієнта оновлено!";
        return RedirectToPage("Index");
    }
}