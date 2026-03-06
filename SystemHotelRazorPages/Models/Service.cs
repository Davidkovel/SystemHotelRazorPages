namespace SystemHotelRazorPages.Models;

public enum ServiceCategory { Food, Spa, Transport, Laundry, Entertainment, Excursion, Other }

public class Service
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ServiceCategory Category { get; set; }
    public decimal Price { get; set; }
    public bool IsAvailable { get; set; } = true;
    public TimeSpan? Duration { get; set; }

    // Navigation
    public ICollection<BookingService> BookingServices { get; set; } = new List<BookingService>();

    public override string ToString() =>
        $"Service #{Id}: {Name} | {Category} | {Price:C}";
}
