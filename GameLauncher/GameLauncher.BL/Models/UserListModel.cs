namespace GameLauncher.BL.Models;

public class UserListModel
{
    public Guid Id { get; init; }
    public required string Username { get; init; }
    public string? FullName => $"{FirstName} {LastName}".Trim(); // Pomocná vlastnost
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
}