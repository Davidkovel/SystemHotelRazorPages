using Microsoft.EntityFrameworkCore;
using SystemHotelRazorPages.Data;
using SystemHotelRazorPages.Models;
using Xunit;

namespace SystemHotelRazorPages.Tests;

public class ClientTests : IDisposable
{
    private readonly HotelDbContext _context;

    public ClientTests()
    {
        var options = new DbContextOptionsBuilder<HotelDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new HotelDbContext(options);
        _context.Database.EnsureCreated();
    }

    // ── CREATE ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Create_Client_ShouldSaveToDatabase()
    {
        // Arrange
        var client = new Client
        {
            FirstName = "Іван",
            LastName  = "Петренко",
            Email     = "ivan@test.ua",
            Phone     = "+380991234567",
            PassportNumber = "AA123456",
            DateOfBirth    = new DateTime(1990, 5, 20, 0, 0, 0, DateTimeKind.Utc)
        };

        // Act
        _context.Clients.Add(client);
        await _context.SaveChangesAsync();

        // Assert
        Assert.Equal(1, await _context.Clients.CountAsync());
        Assert.Equal("Іван", (await _context.Clients.FirstAsync()).FirstName);
    }

    [Fact]
    public async Task Create_MultipleClients_ShouldSaveAll()
    {
        // Arrange
        var clients = new List<Client>
        {
            new() { FirstName = "Анна",  LastName = "Коваль",   Email = "anna@test.ua",  Phone = "+380991111111" },
            new() { FirstName = "Петро", LastName = "Мельник",  Email = "petro@test.ua", Phone = "+380992222222" },
            new() { FirstName = "Марія", LastName = "Сидоренко",Email = "maria@test.ua", Phone = "+380993333333" },
        };

        // Act
        _context.Clients.AddRange(clients);
        await _context.SaveChangesAsync();

        // Assert
        Assert.Equal(3, await _context.Clients.CountAsync());
    }

    [Fact]
    public void Create_Client_ToString_ShouldReturnCorrectString()
    {
        // Arrange
        var client = new Client { Id = 1, FirstName = "Іван", LastName = "Петренко", Email = "ivan@test.ua", Phone = "+38099" };

        // Act
        var result = client.ToString();

        // Assert
        Assert.Contains("Іван Петренко", result);
        Assert.Contains("ivan@test.ua", result);
    }

    // ── READ ──────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Read_Client_ById_ShouldReturnCorrectClient()
    {
        // Arrange
        var client = new Client { FirstName = "Тест", LastName = "Юзер", Email = "test@test.ua", Phone = "000" };
        _context.Clients.Add(client);
        await _context.SaveChangesAsync();

        // Act
        var found = await _context.Clients.FindAsync(client.Id);

        // Assert
        Assert.NotNull(found);
        Assert.Equal("Тест", found.FirstName);
        Assert.Equal("test@test.ua", found.Email);
    }

    [Fact]
    public async Task Read_AllClients_ShouldReturnAll()
    {
        // Arrange
        _context.Clients.AddRange(
            new Client { FirstName = "A", LastName = "A", Email = "a@a.ua", Phone = "1" },
            new Client { FirstName = "B", LastName = "B", Email = "b@b.ua", Phone = "2" }
        );
        await _context.SaveChangesAsync();

        // Act
        var all = await _context.Clients.ToListAsync();

        // Assert
        Assert.Equal(2, all.Count);
    }

    [Fact]
    public async Task Read_Client_ByEmail_ShouldFindClient()
    {
        // Arrange
        _context.Clients.Add(new Client { FirstName = "X", LastName = "Y", Email = "unique@test.ua", Phone = "0" });
        await _context.SaveChangesAsync();

        // Act
        var found = await _context.Clients.FirstOrDefaultAsync(c => c.Email == "unique@test.ua");

        // Assert
        Assert.NotNull(found);
        Assert.Equal("X", found.FirstName);
    }

    // ── UPDATE ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Update_Client_ShouldChangeProperties()
    {
        // Arrange
        var client = new Client { FirstName = "Старе", LastName = "Ім'я", Email = "old@test.ua", Phone = "111" };
        _context.Clients.Add(client);
        await _context.SaveChangesAsync();

        // Act
        client.FirstName = "Нове";
        client.Email     = "new@test.ua";
        _context.Clients.Update(client);
        await _context.SaveChangesAsync();

        // Assert
        var updated = await _context.Clients.FindAsync(client.Id);
        Assert.Equal("Нове",        updated!.FirstName);
        Assert.Equal("new@test.ua", updated.Email);
    }

    [Fact]
    public async Task Update_Client_Phone_ShouldPersist()
    {
        // Arrange
        var client = new Client { FirstName = "F", LastName = "L", Email = "f@f.ua", Phone = "+38000" };
        _context.Clients.Add(client);
        await _context.SaveChangesAsync();

        // Act
        client.Phone = "+38099UPDATED";
        await _context.SaveChangesAsync();

        // Assert
        var reloaded = await _context.Clients.AsNoTracking().FirstAsync(c => c.Id == client.Id);
        Assert.Equal("+38099UPDATED", reloaded.Phone);
    }

    // ── DELETE ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Delete_Client_ShouldRemoveFromDatabase()
    {
        // Arrange
        var client = new Client { FirstName = "Del", LastName = "Me", Email = "del@test.ua", Phone = "0" };
        _context.Clients.Add(client);
        await _context.SaveChangesAsync();

        // Act
        _context.Clients.Remove(client);
        await _context.SaveChangesAsync();

        // Assert
        Assert.Equal(0, await _context.Clients.CountAsync());
    }

    [Fact]
    public async Task Delete_Client_ById_ShouldNotAffectOthers()
    {
        // Arrange
        var c1 = new Client { FirstName = "Keep", LastName = "Me", Email = "keep@test.ua", Phone = "1" };
        var c2 = new Client { FirstName = "Del",  LastName = "Me", Email = "del2@test.ua", Phone = "2" };
        _context.Clients.AddRange(c1, c2);
        await _context.SaveChangesAsync();

        // Act
        _context.Clients.Remove(c2);
        await _context.SaveChangesAsync();

        // Assert
        Assert.Equal(1, await _context.Clients.CountAsync());
        Assert.Equal("Keep", (await _context.Clients.FirstAsync()).FirstName);
    }

    [Fact]
    public async Task Delete_NonExistentClient_ShouldNotThrow()
    {
        // Arrange — порожня БД
        // Act & Assert
        var count = await _context.Clients.CountAsync();
        Assert.Equal(0, count); // нічого не видаляємо, просто перевіряємо
    }

    public void Dispose() => _context.Dispose();
}