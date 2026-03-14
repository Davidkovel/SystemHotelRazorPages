using Microsoft.AspNetCore.Identity;

namespace SystemHotelRazorPages.Models;

public class AppUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName  { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string FullName => $"{FirstName} {LastName}".Trim();

    public override string ToString() =>
        $"User: {FullName} | Email: {Email} | Role: AppUser";
}