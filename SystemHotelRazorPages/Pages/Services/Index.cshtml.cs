using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SystemHotelRazorPages.Data;
using SystemHotelRazorPages.Models;

namespace SystemHotelRazorPages.Pages.Services;

public class IndexModel : PageModel
{
    private readonly HotelDbContext _context;
    public IndexModel(HotelDbContext context) => _context = context;

    public List<Service> ServiceList { get; set; } = new();

    public async Task OnGetAsync() =>
        ServiceList = await _context.Services.OrderBy(s => s.Category).ThenBy(s => s.Name).ToListAsync();
}

public class CreateModel : PageModel
{
    private readonly HotelDbContext _context;
    public CreateModel(HotelDbContext context) => _context = context;

    [BindProperty]
    public Service Service { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        _context.Services.Add(Service);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Послугу '{Service.Name}' додано!";
        return RedirectToPage("Index");
    }
}

public class EditModel : PageModel
{
    private readonly HotelDbContext _context;
    public EditModel(HotelDbContext context) => _context = context;

    [BindProperty]
    public Service Service { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var s = await _context.Services.FindAsync(id);
        if (s == null) return NotFound();
        Service = s;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        _context.Services.Update(Service);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Послугу оновлено!";
        return RedirectToPage("Index");
    }
}

public class DeleteModel : PageModel
{
    private readonly HotelDbContext _context;
    public DeleteModel(HotelDbContext context) => _context = context;

    [BindProperty]
    public Service Service { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var s = await _context.Services.FindAsync(id);
        if (s == null) return NotFound();
        Service = s;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var s = await _context.Services.FindAsync(Service.Id);
        if (s != null) { _context.Services.Remove(s); await _context.SaveChangesAsync(); }
        TempData["Success"] = "Послугу видалено!";
        return RedirectToPage("Index");
    }
}