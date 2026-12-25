namespace Herzz.Services.Database;

public class User : IHasImage
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }

    public int CityId { get; set; }
    public City City { get; set; } = null!;

    public int? ImageId { get; set; }
    public StoredImage? Image { get; set; }

    public ICollection<UserRole> UserRoles { get; set; } = [];
}
