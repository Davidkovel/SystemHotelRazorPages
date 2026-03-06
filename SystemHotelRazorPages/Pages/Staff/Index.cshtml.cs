using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SystemHotelRazorPages.Data;

namespace SystemHotelRazorPages.Pages.Staff;

public class IndexModel : PageModel
{
    private readonly HotelDbContext _context;
    public IndexModel(HotelDbContext context) => _context = context;

    public List<Models.Staff> StaffList { get; set; } = new();

    public async Task OnGetAsync() =>
        StaffList = await _context.Staff.OrderBy(s => s.LastName).ToListAsync();
}

public class CreateModel : PageModel
{
    private readonly HotelDbContext _context;
    public CreateModel(HotelDbContext context) => _context = context;

    [BindProperty]
    public Models.Staff Staff { get; set; } = new() { HireDate = DateTime.Today };

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        _context.Staff.Add(Staff);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"{Staff.FirstName} {Staff.LastName} доданий до персоналу!";
        return RedirectToPage("Index");
    }
}

public class EditModel : PageModel
{
    private readonly HotelDbContext _context;
    public EditModel(HotelDbContext context) => _context = context;

    [BindProperty]
    public Models.Staff Staff { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var s = await _context.Staff.FindAsync(id);
        if (s == null) return NotFound();
        Staff = s;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        _context.Staff.Update(Staff);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Дані співробітника оновлено!";
        return RedirectToPage("Index");
    }
}

public class DeleteModel : PageModel
{
    private readonly HotelDbContext _context;
    public DeleteModel(HotelDbContext context) => _context = context;

    [BindProperty]
    public Models.Staff Staff { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var s = await _context.Staff.FindAsync(id);
        if (s == null) return NotFound();
        Staff = s;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var s = await _context.Staff.FindAsync(Staff.Id);
        if (s != null) { _context.Staff.Remove(s); await _context.SaveChangesAsync(); }
        TempData["Success"] = "Співробітника видалено!";
        return RedirectToPage("Index");
    }
}