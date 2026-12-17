namespace FSD_Assignment2.Domain;

public sealed class AppUser
{
    public required string Id { get; set; }
    public required string Email { get; set; }
    public required string PasswordHash { get; set; }
}
