namespace GameLauncher.BL.Models;

public record UserDetailModel
{
    public Guid Id { get; init; }
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
    public required string Username { get; init; }
    public required string Email { get; init; }
    
    // Libraries that belong to the user
    public List<LibraryListModel> Libraries { get; init; } = new();
}