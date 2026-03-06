using SystemHotelRazorPages.Models;
using Microsoft.EntityFrameworkCore;

namespace SystemHotelRazorPages.Data;

public class HotelDbContext : DbContext
{
    public HotelDbContext(DbContextOptions<HotelDbContext> options) : base(options) { }

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Staff> Staff => Set<Staff>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<BookingService> BookingServices => Set<BookingService>();
    public DbSet<Review> Reviews => Set<Review>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Client
        modelBuilder.Entity<Client>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.FirstName).IsRequired().HasMaxLength(100);
            e.Property(x => x.LastName).IsRequired().HasMaxLength(100);
            e.Property(x => x.Email).IsRequired().HasMaxLength(200);
            e.HasIndex(x => x.Email).IsUnique();
            e.Property(x => x.PassportNumber).HasMaxLength(50);
        });

        // Room
        modelBuilder.Entity<Room>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.RoomNumber).IsRequired().HasMaxLength(10);
            e.HasIndex(x => x.RoomNumber).IsUnique();
            e.Property(x => x.PricePerNight).HasColumnType("decimal(10,2)");
        });

        // Booking
        modelBuilder.Entity<Booking>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.TotalAmount).HasColumnType("decimal(12,2)");

            e.HasOne(x => x.Client)
             .WithMany(x => x.Bookings)
             .HasForeignKey(x => x.ClientId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Room)
             .WithMany(x => x.Bookings)
             .HasForeignKey(x => x.RoomId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // Staff
        modelBuilder.Entity<Staff>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Salary).HasColumnType("decimal(10,2)");
        });

        // Service
        modelBuilder.Entity<Service>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Price).HasColumnType("decimal(10,2)");
        });

        // BookingService
        modelBuilder.Entity<BookingService>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.UnitPrice).HasColumnType("decimal(10,2)");

            e.HasOne(x => x.Booking)
             .WithMany(x => x.BookingServices)
             .HasForeignKey(x => x.BookingId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.Service)
             .WithMany(x => x.BookingServices)
             .HasForeignKey(x => x.ServiceId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // Review
        modelBuilder.Entity<Review>(e =>
        {
            e.HasKey(x => x.Id);

            e.HasOne(x => x.Client)
             .WithMany()
             .HasForeignKey(x => x.ClientId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Booking)
             .WithMany()
             .HasForeignKey(x => x.BookingId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // Seed data
        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Room>().HasData(
            new Room { Id = 1, RoomNumber = "101", Type = RoomType.Standard, Floor = 1, Capacity = 2, PricePerNight = 80m, Description = "Стандартний номер з двома ліжками", Status = RoomStatus.Available },
            new Room { Id = 2, RoomNumber = "102", Type = RoomType.Standard, Floor = 1, Capacity = 1, PricePerNight = 60m, Description = "Стандартний одномісний номер", Status = RoomStatus.Available },
            new Room { Id = 3, RoomNumber = "201", Type = RoomType.Deluxe, Floor = 2, Capacity = 2, PricePerNight = 150m, Description = "Deluxe номер з видом на море", HasSeaView = true, Status = RoomStatus.Available },
            new Room { Id = 4, RoomNumber = "301", Type = RoomType.Suite, Floor = 3, Capacity = 4, PricePerNight = 300m, Description = "Сюїт з балконом", HasBalcony = true, HasSeaView = true, Status = RoomStatus.Available },
            new Room { Id = 5, RoomNumber = "401", Type = RoomType.Presidential, Floor = 4, Capacity = 6, PricePerNight = 800m, Description = "Президентський люкс", HasBalcony = true, HasSeaView = true, Status = RoomStatus.Available }
        );

        modelBuilder.Entity<Service>().HasData(
            new Service { Id = 1, Name = "Сніданок", Category = ServiceCategory.Food, Price = 15m, Description = "Шведський стіл", IsAvailable = true },
            new Service { Id = 2, Name = "СПА-процедури", Category = ServiceCategory.Spa, Price = 80m, Description = "Масаж, сауна", IsAvailable = true },
            new Service { Id = 3, Name = "Трансфер з аеропорту", Category = ServiceCategory.Transport, Price = 40m, Description = "Зустріч у аеропорту", IsAvailable = true },
            new Service { Id = 4, Name = "Прання", Category = ServiceCategory.Laundry, Price = 20m, Description = "Прання та прасування одягу", IsAvailable = true },
            new Service { Id = 5, Name = "Екскурсія по місту", Category = ServiceCategory.Excursion, Price = 35m, Description = "Оглядова екскурсія", IsAvailable = true }
        );

        modelBuilder.Entity<Staff>().HasData(
            new Staff { Id = 1, FirstName = "Олена", LastName = "Коваленко", Position = StaffPosition.Manager, Email = "manager@hotel.ua", Phone = "+380991234567", Salary = 45000m, HireDate = new DateTime(2020, 3, 15, 0, 0, 0, DateTimeKind.Utc), IsActive = true },
            new Staff { Id = 2, FirstName = "Іван", LastName = "Петренко", Position = StaffPosition.Receptionist, Email = "reception@hotel.ua", Phone = "+380992345678", Salary = 25000m, HireDate = new DateTime(2021, 6, 1, 0, 0, 0, DateTimeKind.Utc), IsActive = true },
            new Staff { Id = 3, FirstName = "Марія", LastName = "Сидоренко", Position = StaffPosition.Housekeeper, Email = "house@hotel.ua", Phone = "+380993456789", Salary = 18000m, HireDate = new DateTime(2022, 1, 10, 0, 0, 0, DateTimeKind.Utc), IsActive = true }
        );
    }
}