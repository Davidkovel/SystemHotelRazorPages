namespace SystemHotelRazorPages.Models;

public class Review
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public int BookingId { get; set; }
    public int Rating { get; set; } // 1-5
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsPublished { get; set; } = false;

    // Navigation
    public Client Client { get; set; } = null!;
    public Booking Booking { get; set; } = null!;

    public override string ToString() =>
        $"Review #{Id} | Client: {Client?.FirstName} {Client?.LastName} | Rating: {Rating}/5 | {CreatedAt:dd.MM.yyyy}";
}
