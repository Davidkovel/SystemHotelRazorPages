namespace SystemHotelRazorPages.Models;

public enum BookingStatus { Pending, Confirmed, CheckedIn, CheckedOut, Cancelled }
public enum PaymentStatus { Unpaid, PartiallyPaid, Paid, Refunded }

public class Booking
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public int RoomId { get; set; }
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.Pending;
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Unpaid;
    public decimal TotalAmount { get; set; }
    public int NumberOfGuests { get; set; }
    public string? SpecialRequests { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Client Client { get; set; } = null!;
    public Room Room { get; set; } = null!;
    public ICollection<BookingService> BookingServices { get; set; } = new List<BookingService>();

    public int NightsCount => (CheckOutDate - CheckInDate).Days;

    public override string ToString() =>
        $"Booking #{Id} | Room {Room?.RoomNumber} | {Client?.FirstName} {Client?.LastName} | {CheckInDate:dd.MM.yyyy}–{CheckOutDate:dd.MM.yyyy} | {Status}";
}