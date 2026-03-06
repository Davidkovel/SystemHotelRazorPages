namespace SystemHotelRazorPages.Models;

public class BookingService
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    public int ServiceId { get; set; }
    public int Quantity { get; set; } = 1;
    public DateTime OrderedAt { get; set; } = DateTime.UtcNow;
    public decimal UnitPrice { get; set; }
    public string? Notes { get; set; }

    // Navigation
    public Booking Booking { get; set; } = null!;
    public Service Service { get; set; } = null!;

    public decimal TotalPrice => UnitPrice * Quantity;

    public override string ToString() =>
        $"BookingService: Booking#{BookingId} | {Service?.Name} x{Quantity} | {TotalPrice:C}";
}
