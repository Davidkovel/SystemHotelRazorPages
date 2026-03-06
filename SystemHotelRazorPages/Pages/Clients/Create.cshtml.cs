using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SystemHotelRazorPages.Data;
using SystemHotelRazorPages.Models;

namespace SystemHotelRazorPages.Pages.Clients;

public class CreateModel : PageModel
{
    private readonly HotelDbContext _context;
    public CreateModel(HotelDbContext context) => _context = context;

    [BindProperty]
    public Client Client { get; set; } = new() { DateOfBirth = DateTime.Today.AddYears(-30) };

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        _context.Clients.Add(Client);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Клієнта {Client.FirstName} {Client.LastName} успішно додано!";
        return RedirectToPage("Index");
    }
}