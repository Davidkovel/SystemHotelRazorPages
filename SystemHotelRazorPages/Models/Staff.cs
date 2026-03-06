namespace SystemHotelRazorPages.Models;

public enum StaffPosition { Manager, Receptionist, Housekeeper, Concierge, Chef, Security, Maintenance }

public class Staff
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public StaffPosition Position { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public decimal Salary { get; set; }
    public DateTime HireDate { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }

    public override string ToString() =>
        $"Staff #{Id}: {FirstName} {LastName} | {Position} | Hired: {HireDate:dd.MM.yyyy}";
}