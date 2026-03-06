using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SystemHotelRazorPages.Data;
using SystemHotelRazorPages.Models;

namespace SystemHotelRazorPages.Pages.Clients;

public class DeleteModel : PageModel
{
    private readonly HotelDbContext _context;
    public DeleteModel(HotelDbContext context) => _context = context;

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
        var client = await _context.Clients.FindAsync(Client.Id);
        if (client != null)
        {
            _context.Clients.Remove(client);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Клієнта видалено!";
        }
        return RedirectToPage("Index");
    }
}