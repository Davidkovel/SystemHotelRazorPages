namespace SystemHotelRazorPages.Models;

public enum RoomType { Standard, Deluxe, Suite, Presidential }
public enum RoomStatus { Available, Occupied, Maintenance, Reserved }

public class Room
{
    public int Id { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    public RoomType Type { get; set; }
    public RoomStatus Status { get; set; } = RoomStatus.Available;
    public int Floor { get; set; }
    public int Capacity { get; set; }
    public decimal PricePerNight { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool HasBalcony { get; set; }
    public bool HasSeaView { get; set; }

    // Navigation
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    public override string ToString() =>
        $"Room #{RoomNumber} | {Type} | Floor {Floor} | {PricePerNight:C}/night | {Status}";
}
